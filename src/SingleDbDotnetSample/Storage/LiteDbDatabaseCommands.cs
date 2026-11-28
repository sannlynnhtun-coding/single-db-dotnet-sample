namespace SingleDbDotnetSample.Storage;

internal sealed class LiteDbDatabaseCommands(string path) : IDatabaseCommands
{
    private readonly BsonMapper mapper = new()
    {
        SerializeNullValues = true,
        TrimWhitespace = false,
        EmptyStringToNull = false
    };

    public IReadOnlyList<T> Query<T>(string command, object? parameters)
    {
        #region Map BSON results and buffer them before closing the file

        var values = Bind(parameters);
        using var database = DatabaseFile.OpenLiteDb(path, mapper);
        using var reader = database.Execute(command, values);

        var rows = new List<T>();
        while (reader.Read())
        {
            rows.Add(mapper.Deserialize<T>(reader.Current));
        }

        return rows;

        #endregion
    }

    public int Execute(string command, object? parameters)
    {
        #region Read the affected document count when the engine returns one

        var values = Bind(parameters);
        using var database = DatabaseFile.OpenLiteDb(path, mapper);
        using var reader = database.Execute(command, values);

        return reader.Read() && reader.Current.IsInt32 ? reader.Current.AsInt32 : -1;

        #endregion
    }

    public void InsertDocument<T>(string collection, T document) where T : class
    {
        #region Store the document as BSON without interpolating it into a command

        using var database = DatabaseFile.OpenLiteDb(path, mapper);
        database.GetCollection<T>(collection).Insert(document);

        #endregion
    }

    public void UpsertDocument<T>(string collection, T document) where T : class
    {
        #region Preserve LiteDB's atomic upsert for the demo

        using var database = DatabaseFile.OpenLiteDb(path, mapper);
        database.GetCollection<T>(collection).Upsert(document);

        #endregion
    }

    private BsonDocument Bind(object? parameters)
    {
        #region Preserve parameter names independently of BSON document mapping

        if (parameters is BsonDocument document)
        {
            return document;
        }

        var values = new BsonDocument();
        if (parameters is null)
        {
            return values;
        }

        foreach (var property in parameters.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public))
        {
            if (property.GetMethod?.IsPublic == true && property.GetIndexParameters().Length == 0)
            {
                var value = property.GetValue(parameters);
                values[property.Name] = value is null ? BsonValue.Null : mapper.Serialize(value.GetType(), value);
            }
        }

        return values;

        #endregion
    }
}
