namespace SingleDbDotnetSample.Storage.Notebooks;

internal sealed class NotebookAssignments(SampleDatabase database)
{
    private bool UsesDocuments => database.Provider == DatabaseProvider.LiteDb;

    public void Assign(int notebookId, int noteId)
    {
        #region Assign an existing note

        var command = UsesDocuments
            ? "UPDATE notes SET notebookId = @notebookId WHERE _id = @noteId"
            : "UPDATE notes SET notebook_id = $notebookId WHERE id = $noteId";

        database.Client.Execute(command, new
        {
            notebookId,
            noteId
        });

        #endregion
    }

    public IReadOnlyList<SampleRecord> ListNotes(int notebookId)
    {
        #region Read the notebook's notes in ID order

        var parameters = new
        {
            notebookId
        };

        return UsesDocuments
            ? ReadDocuments("SELECT $ FROM notes WHERE notebookId = @notebookId ORDER BY _id", parameters)
            : ReadRows("SELECT id, text FROM notes WHERE notebook_id = $notebookId ORDER BY id", parameters);

        #endregion
    }

    public IReadOnlyList<SampleRecord> ListUnassignedNotes()
    {
        #region Read notes without a notebook in ID order

        return UsesDocuments
            ? ReadDocuments("SELECT $ FROM notes WHERE notebookId = null ORDER BY _id")
            : ReadRows("SELECT id, text FROM notes WHERE notebook_id IS NULL ORDER BY id");

        #endregion
    }

    public bool HasNotes(int notebookId)
    {
        #region Check for a note before deleting its notebook

        var parameters = new
        {
            notebookId
        };

        return UsesDocuments
            ? database.Client.Query<BsonDocument>("SELECT $ FROM notes WHERE notebookId = @notebookId LIMIT 1", parameters)
                .Count > 0
            : database.Client.Query<int>("SELECT id FROM notes WHERE notebook_id = $notebookId LIMIT 1", parameters)
                .Count > 0;

        #endregion
    }

    public bool Move(int sourceId, int destinationId, int noteId)
    {
        #region Update the notebook only if the source still matches

        var command = UsesDocuments
            ? "UPDATE notes SET notebookId = @destinationId WHERE _id = @noteId AND notebookId = @sourceId"
            : "UPDATE notes SET notebook_id = $destinationId WHERE id = $noteId AND notebook_id = $sourceId";

        return database.Client.Execute(command, new
        {
            sourceId,
            destinationId,
            noteId
        }) > 0;

        #endregion
    }

    public bool Unassign(int notebookId, int noteId)
    {
        #region Clear the notebook ID only if the assignment still matches

        var command = UsesDocuments
            ? "UPDATE notes SET notebookId = null WHERE _id = @noteId AND notebookId = @notebookId"
            : "UPDATE notes SET notebook_id = NULL WHERE id = $noteId AND notebook_id = $notebookId";

        return database.Client.Execute(command, new
        {
            notebookId,
            noteId
        }) > 0;

        #endregion
    }

    #region Map note rows and documents

    private IReadOnlyList<SampleRecord> ReadDocuments(string command, object? parameters = null) =>
        database.Client.Query<BsonDocument>(command, parameters)
            .Select(note => new SampleRecord(note["_id"].AsInt32, note["text"].AsString))
            .ToArray();

    private IReadOnlyList<SampleRecord> ReadRows(string command, object? parameters = null) =>
        database.Client.Query<(int Id, string Text)>(command, parameters)
            .Select(note => new SampleRecord(note.Id, note.Text))
            .ToArray();

    #endregion
}
