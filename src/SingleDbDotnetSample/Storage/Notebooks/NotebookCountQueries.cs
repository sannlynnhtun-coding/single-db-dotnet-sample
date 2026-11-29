namespace SingleDbDotnetSample.Storage.Notebooks;

internal sealed record NotebookNoteCount(int Id, string Title, long NoteCount);

internal static class NotebookCountQueries
{
    #region Run the report in one transaction

    public static Result<IReadOnlyList<NotebookNoteCount>> List(SampleDatabase database) =>
        database.InTransaction(active =>
            Result<IReadOnlyList<NotebookNoteCount>>.Success(Read(active)));

    #endregion

    private static IReadOnlyList<NotebookNoteCount> Read(SampleDatabase database)
    {
        #region Count document assignments and keep notebooks without matches

        if (database.Provider == DatabaseProvider.LiteDb)
        {
            var counts = database.Client.Query<BsonDocument>("SELECT $ FROM notes WHERE notebookId != null")
                .GroupBy(link => link["notebookId"].AsInt32)
                .ToDictionary(group => group.Key, group => group.LongCount());

            return database.CreateStore(SampleTable.Notebooks)
                .List()
                .Select(notebook => new NotebookNoteCount(
                    notebook.Id,
                    notebook.Text,
                    counts.GetValueOrDefault(notebook.Id)))
                .ToArray();
        }

        #endregion

        #region Count SQL assignment rows with a left join

        new SqlSampleStore(database.Client, SampleTable.Notebooks).EnsureTable();

        return database.Client.Query<(int Id, string Title, long NoteCount)>("""
            SELECT n.id, n.title, COUNT(a.id)
            FROM notebooks AS n
            LEFT JOIN notes AS a ON a.notebook_id = n.id
            GROUP BY n.id, n.title
            ORDER BY n.id
            """)
            .Select(row => new NotebookNoteCount(row.Id, row.Title, row.NoteCount))
            .ToArray();

        #endregion
    }
}
