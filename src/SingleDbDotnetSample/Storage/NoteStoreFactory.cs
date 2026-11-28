namespace SingleDbDotnetSample.Storage;

internal static class NoteStoreFactory
{
    public static Result<INoteStore> Select(string provider, string directory)
    {
        #region Match the provider to its database file

        var location = Path.GetFullPath(directory);
        INoteStore? store = provider.ToLowerInvariant() switch
        {
            "turso" => new SqlNoteStore(new DatabaseClient(DatabaseProvider.Turso, Path.Combine(location, "notes.turso.db"))),
            "sqlite" => new SqlNoteStore(new DatabaseClient(DatabaseProvider.Sqlite, Path.Combine(location, "notes.sqlite.db"))),
            "litedb" => new LiteDbNoteStore(new DatabaseClient(DatabaseProvider.LiteDb, Path.Combine(location, "notes.litedb"))),
            "duckdb" => new SqlNoteStore(new DatabaseClient(DatabaseProvider.DuckDb, Path.Combine(location, "notes.duckdb"))),
            _ => null
        };

        if (store is null)
        {
            return Result<INoteStore>.Failure(new Error("provider.unknown", "Choose a supported database provider."));
        }

        return Result<INoteStore>.Success(store);

        #endregion
    }
}
