namespace SingleDbDotnetSample.Storage;

internal sealed class LiteDbNoteStore(DatabaseClient database) : INoteStore
{
    public bool Add(Note note)
    {
        #region Insert a new document and recognize duplicate IDs

        try
        {
            database.InsertDocument("notes", ToDocument(note));

            return true;
        }
        catch (LiteException exception) when (exception.ErrorCode == LiteException.INDEX_DUPLICATE_KEY)
        {
            return false;
        }

        #endregion
    }

    #region Read, update, and delete notes

    public Note? Find(int id) =>
        database.Query<BsonDocument>("SELECT $ FROM notes WHERE _id = @id", new
            {
                id
            })
            .Select(ToNote)
            .SingleOrDefault();

    public IReadOnlyList<Note> List() =>
        database.Query<BsonDocument>("SELECT $ FROM notes ORDER BY _id")
            .Select(ToNote)
            .ToArray();

    public bool Update(Note note) =>
        database.Execute("UPDATE notes SET text = @Text WHERE _id = @Id", note) > 0;

    public bool Remove(int id) =>
        database.Execute("DELETE notes WHERE _id = @id", new
        {
            id
        }) > 0;

    public IReadOnlyList<Note> SaveAndList(Note note)
    {
        database.UpsertDocument("notes", ToDocument(note));

        return List();
    }

    #endregion

    #region Map the existing note document shape

    private static BsonDocument ToDocument(Note note) => new()
    {
        ["_id"] = note.Id,
        ["text"] = note.Text
    };

    private static Note ToNote(BsonDocument document) =>
        new(document["_id"].AsInt32, document["text"].AsString);

    #endregion
}
