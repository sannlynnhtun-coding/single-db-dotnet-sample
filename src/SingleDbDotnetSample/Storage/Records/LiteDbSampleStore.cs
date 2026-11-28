namespace SingleDbDotnetSample.Storage.Records;

internal sealed class LiteDbSampleStore(DatabaseClient database, SampleTable table) : ISampleStore
{
    public bool Add(SampleRecord note)
    {
        #region Insert a new document and recognize duplicate IDs

        try
        {
            database.InsertDocument(table.Name, ToDocument(note));

            return true;
        }
        catch (LiteException exception) when (exception.ErrorCode == LiteException.INDEX_DUPLICATE_KEY)
        {
            return false;
        }

        #endregion
    }

    #region Read, update, and delete sample records

    public SampleRecord? Find(int id) =>
        database.Query<BsonDocument>($"SELECT $ FROM {table.Name} WHERE _id = @id", new
            {
                id
            })
            .Select(ToSampleRecord)
            .SingleOrDefault();

    public IReadOnlyList<SampleRecord> List() =>
        database.Query<BsonDocument>($"SELECT $ FROM {table.Name} ORDER BY _id")
            .Select(ToSampleRecord)
            .ToArray();

    public bool Update(SampleRecord note) =>
        database.Execute($"UPDATE {table.Name} SET {table.ValueColumn} = @Text WHERE _id = @Id", note) > 0;

    public bool Remove(int id) =>
        database.Execute($"DELETE {table.Name} WHERE _id = @id", new
        {
            id
        }) > 0;

    public IReadOnlyList<SampleRecord> SaveAndList(SampleRecord note)
    {
        if (!Update(note))
        {
            database.InsertDocument(table.Name, ToDocument(note));
        }

        return List();
    }

    #endregion

    #region Map the BSON fields for the selected collection

    private BsonDocument ToDocument(SampleRecord note) => new()
    {
        ["_id"] = note.Id,
        [table.ValueColumn] = note.Text
    };

    private SampleRecord ToSampleRecord(BsonDocument document) =>
        new(document["_id"].AsInt32, document[table.ValueColumn].AsString);

    #endregion
}
