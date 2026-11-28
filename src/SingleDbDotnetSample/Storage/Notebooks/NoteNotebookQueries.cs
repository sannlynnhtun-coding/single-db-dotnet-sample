namespace SingleDbDotnetSample.Storage.Notebooks;

internal sealed record NoteWithNotebook(int Id, string Text, string? NotebookTitle);

internal static class NoteNotebookQueries
{
    public static IReadOnlyList<NoteWithNotebook> List(SampleDatabase database)
    {
        #region Resolve document assignments and preserve every note

        if (database.Provider == DatabaseProvider.LiteDb)
        {
            var assignments = database.Client.Query<BsonDocument>("SELECT $ FROM notebook_notes")
                .ToDictionary(link => link["_id"].AsInt32, link => link["notebookId"].AsInt32);

            var titles = database.CreateStore(SampleTable.Notebooks)
                .List()
                .ToDictionary(notebook => notebook.Id, notebook => notebook.Text);

            return database.CreateStore(SampleTable.Notes)
                .List()
                .Select(note => new NoteWithNotebook(
                    note.Id,
                    note.Text,
                    assignments.TryGetValue(note.Id, out var notebookId) ? titles.GetValueOrDefault(notebookId) : null))
                .ToArray();
        }

        #endregion

        #region Read notes and their optional notebook titles with left joins

        new SqlSampleStore(database.Client, SampleTable.Notes).EnsureTable();
        new SqlSampleStore(database.Client, SampleTable.Notebooks).EnsureTable();
        NotebookAssignmentTable.Ensure(database.Client);

        return database.Client.Query<(int Id, string Text, string? NotebookTitle)>("""
            SELECT n.id, n.text, b.title
            FROM notes AS n
            LEFT JOIN notebook_notes AS a ON a.note_id = n.id
            LEFT JOIN notebooks AS b ON b.id = a.notebook_id
            ORDER BY n.id
            """)
            .Select(row => new NoteWithNotebook(row.Id, row.Text, row.NotebookTitle))
            .ToArray();

        #endregion
    }
}
