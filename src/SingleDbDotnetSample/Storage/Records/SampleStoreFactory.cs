namespace SingleDbDotnetSample.Storage.Records;

internal static class SampleStoreFactory
{
    public static Result<SampleDatabase> Select(string provider, string directory)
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
            return Result<SampleDatabase>.Failure(new Error("provider.unknown", "Choose a supported database provider."));
        }

        #endregion

        #region Compose the sample store around the generic client

        var (selectedProvider, file) = database.Value;
        var client = new DatabaseClient(selectedProvider, Path.Combine(directory, file));

        return Result<SampleDatabase>.Success(new SampleDatabase(selectedProvider, client));

        #endregion
    }
}
