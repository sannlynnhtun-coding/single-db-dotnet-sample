namespace SingleDbDotnetSample.Features.Notes.NoteSample.Run.Tasks;

internal static class SelectNoteStore
{
    public static Result<INoteStore> Select(string[] args)
    {
        #region Validate the provider argument

        if (args.Length != 1)
        {
            return Result<INoteStore>.Failure(new Error("provider.usage", "Supply exactly one database provider."));
        }

        #endregion

        #region Select the strategy and its database file

        INoteStore? store = args[0].ToLowerInvariant() switch
        {
            "turso" => new TursoNoteStore(Path.Combine("data", "notes.turso.db")),
            "sqlite" => new SqliteNoteStore(Path.Combine("data", "notes.sqlite.db")),
            "litedb" => new LiteDbNoteStore(Path.Combine("data", "notes.litedb")),
            "duckdb" => new DuckDbNoteStore(Path.Combine("data", "notes.duckdb")),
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
