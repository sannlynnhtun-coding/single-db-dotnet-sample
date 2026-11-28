namespace SingleDbDotnetSample.Storage.Notebooks;

internal sealed record NotebookNoteCount(int Id, string Title, long NoteCount);

internal static class NotebookCountQueries
{
    public static IReadOnlyList<NotebookNoteCount> List(SampleDatabase database)
    {
        #region Count document assignments and keep notebooks without matches

        if (database.Provider == DatabaseProvider.LiteDb)
        {
            var counts = database.Client.Query<BsonDocument>("SELECT $ FROM notebook_notes")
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
        NotebookAssignmentTable.Ensure(database.Client);

        return database.Client.Query<(int Id, string Title, long NoteCount)>("""
            SELECT n.id, n.title, COUNT(a.note_id)
            FROM notebooks AS n
            LEFT JOIN notebook_notes AS a ON a.notebook_id = n.id
            GROUP BY n.id, n.title
            ORDER BY n.id
            """)
            .Select(row => new NotebookNoteCount(row.Id, row.Title, row.NoteCount))
            .ToArray();

        #endregion
    }
}
