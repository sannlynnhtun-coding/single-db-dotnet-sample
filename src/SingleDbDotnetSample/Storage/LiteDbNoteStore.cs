namespace SingleDbDotnetSample.Storage;

internal sealed class LiteDbNoteStore(string path) : INoteStore
{
    public IReadOnlyList<Note> SaveAndList(Note note)
    {
        #region Save the note document

        var settings = new ConnectionString
        {
            Filename = path
        };

        using var database = new LiteDatabase(settings);
        var notes = database.GetCollection<BsonDocument>("notes");
        notes.Upsert(new BsonDocument
        {
            ["_id"] = note.Id,
            ["text"] = note.Text
        });

        #endregion

        #region Read the notes in ID order

        return notes.Query()
            .OrderBy("_id")
            .ToList()
            .Select(document => new Note(document["_id"].AsInt32, document["text"].AsString))
            .ToArray();

        #endregion
    }
}
