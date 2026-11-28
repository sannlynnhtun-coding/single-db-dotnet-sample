namespace SingleDbDotnetSample.Storage.Commands;

internal sealed class LiteDbDatabaseCommands(string path, LiteDatabase? active = null) : IDatabaseCommands
{
    private readonly BsonMapper mapper = new()
    {
        SerializeNullValues = true,
        TrimWhitespace = false,
        EmptyStringToNull = false
    };

    public IReadOnlyList<T> Query<T>(string command, object? parameters) =>
        UseDatabase(database =>
        {
            #region Map BSON results before closing the reader

            using var reader = database.Execute(command, Bind(parameters));
            var rows = new List<T>();
            while (reader.Read())
            {
                rows.Add(mapper.Deserialize<T>(reader.Current));
            }

            return rows;

            #endregion
        });

    public int Execute(string command, object? parameters) =>
        UseDatabase(database =>
        {
            #region Read the affected document count when available

            using var reader = database.Execute(command, Bind(parameters));

            return reader.Read() && reader.Current.IsInt32 ? reader.Current.AsInt32 : -1;

            #endregion
        });

    #region Store typed BSON documents

    public void InsertDocument<T>(string collection, T document) where T : class =>
        UseDatabase(database => database.GetCollection<T>(collection).Insert(document));

    public void UpsertDocument<T>(string collection, T document) where T : class =>
        UseDatabase(database => database.GetCollection<T>(collection).Upsert(document));

    #endregion

    public T InTransaction<T>(Func<IDatabaseCommands, T> work, Func<T, bool> shouldCommit)
    {
        #region Keep the document database open through commit or rollback

        if (active is not null)
        {
            throw new InvalidOperationException("Nested database transactions are not supported.");
        }

        using var database = DatabaseFile.OpenLiteDb(path, mapper);
        if (!database.BeginTrans())
        {
            throw new InvalidOperationException("LiteDB could not start a transaction.");
        }

        try
        {
            var result = work(new LiteDbDatabaseCommands(path, database));
            if (!shouldCommit(result))
            {
                database.Rollback();

                return result;
            }

            if (!database.Commit())
            {
                throw new InvalidOperationException("LiteDB could not commit the transaction.");
            }

            return result;
        }
        catch
        {
            database.Rollback();
            throw;
        }

        #endregion
    }

    private T UseDatabase<T>(Func<LiteDatabase, T> work)
    {
        #region Reuse the current database or open it for this command

        if (active is not null)
        {
            return work(active);
        }

        using var database = DatabaseFile.OpenLiteDb(path, mapper);

        return work(database);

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
