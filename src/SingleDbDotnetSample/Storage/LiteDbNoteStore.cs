namespace SingleDbDotnetSample.Storage;

internal sealed class LiteDbNoteStore(string path) : INoteStore
{
    public bool Add(Note note)
    {
        #region Insert a new document and recognize duplicate IDs

        using var database = Open();
        var collection = database.GetCollection<BsonDocument>("notes");
        try
        {
            collection.Insert(ToDocument(note));

            return true;
        }
        catch (LiteException exception) when (exception.ErrorCode == LiteException.INDEX_DUPLICATE_KEY)
        {
            return false;
        }

        #endregion
    }

    public Note? Find(int id)
    {
        #region Read one document by ID

        using var database = Open();
        var document = database.GetCollection<BsonDocument>("notes").FindById(id);

        return document is null ? null : ToNote(document);

        #endregion
    }

    public IReadOnlyList<Note> List()
    {
        #region Read the notes in ID order

        using var database = Open();

        return List(database.GetCollection<BsonDocument>("notes"));

        #endregion
    }

    public bool Update(Note note)
    {
        #region Update an existing document

        using var database = Open();

        return database.GetCollection<BsonDocument>("notes").Update(ToDocument(note));

        #endregion
    }

    public bool Remove(int id)
    {
        #region Delete a document by ID

        using var database = Open();

        return database.GetCollection<BsonDocument>("notes").Delete(id);

        #endregion
    }

    public IReadOnlyList<Note> SaveAndList(Note note)
    {
        #region Upsert the demo document and read the notes

        using var database = Open();
        var collection = database.GetCollection<BsonDocument>("notes");
        collection.Upsert(ToDocument(note));

        return List(collection);

        #endregion
    }

    #region Open the database and map note documents

    private LiteDatabase Open()
    {
        path.EnsureDatabaseDirectory();

        return new LiteDatabase(new ConnectionString
        {
            Filename = path
        });
    }

    private static IReadOnlyList<Note> List(ILiteCollection<BsonDocument> collection) =>
        collection.Query()
            .OrderBy("_id")
            .ToList()
            .Select(ToNote)
            .ToArray();

    private static BsonDocument ToDocument(Note note) => new()
    {
        ["_id"] = note.Id,
        ["text"] = note.Text
    };

    private static Note ToNote(BsonDocument document) =>
        new(document["_id"].AsInt32, document["text"].AsString);

    #endregion
}
