namespace SingleDbDotnetSample.Storage.Notebooks;

internal sealed record NoteWithNotebook(int Id, string Text, string? NotebookTitle);

internal static class NoteNotebookQueries
{
    #region Run the report in one transaction

    public static Result<IReadOnlyList<NoteWithNotebook>> List(SampleDatabase database) =>
        database.InTransaction(active =>
            Result<IReadOnlyList<NoteWithNotebook>>.Success(Read(active)));

    #endregion

    private static IReadOnlyList<NoteWithNotebook> Read(SampleDatabase database)
    {
        #region Read document notes and their optional notebook titles

        if (database.Provider == DatabaseProvider.LiteDb)
        {
            var titles = database.CreateStore(SampleTable.Notebooks)
                .List()
                .ToDictionary(notebook => notebook.Id, notebook => notebook.Text);

            return database.Client.Query<BsonDocument>("SELECT $ FROM notes ORDER BY _id")
                .Select(note => new NoteWithNotebook(
                    note["_id"].AsInt32,
                    note["text"].AsString,
                    note["notebookId"].IsInt32 ? titles.GetValueOrDefault(note["notebookId"].AsInt32) : null))
                .ToArray();
        }

        #endregion

        #region Read SQL notes and their optional notebook titles with a left join

        new SqlSampleStore(database.Client, SampleTable.Notebooks).EnsureTable();

        return database.Client.Query<(int Id, string Text, string? NotebookTitle)>("""
            SELECT n.id, n.text, b.title
            FROM notes AS n
            LEFT JOIN notebooks AS b ON b.id = n.notebook_id
            ORDER BY n.id
            """)
            .Select(row => new NoteWithNotebook(row.Id, row.Text, row.NotebookTitle))
            .ToArray();

        #endregion
    }
}
