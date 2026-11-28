namespace SingleDbDotnetSample.Storage;

internal static class SampleStoreFactory
{
    public static Result<ISampleStore> Select(string provider, string directory, SampleTable table)
    {
        #region Identify the provider and its existing database file

        (DatabaseProvider Provider, string File)? database = provider.ToLowerInvariant() switch
        {
            "turso" => (DatabaseProvider.Turso, "notes.turso.db"),
            "sqlite" => (DatabaseProvider.Sqlite, "notes.sqlite.db"),
            "litedb" => (DatabaseProvider.LiteDb, "notes.litedb"),
            "duckdb" => (DatabaseProvider.DuckDb, "notes.duckdb"),
            _ => null
        };

        if (database is null)
        {
            return Result<ISampleStore>.Failure(new Error("provider.unknown", "Choose a supported database provider."));
        }

        #endregion

        #region Compose the sample store around the generic client

        var (selectedProvider, file) = database.Value;
        var client = new DatabaseClient(selectedProvider, Path.Combine(directory, file));
        ISampleStore store = selectedProvider == DatabaseProvider.LiteDb
            ? new LiteDbSampleStore(client, table)
            : new SqlSampleStore(client, table);

        return Result<ISampleStore>.Success(store);

        #endregion
    }
}
