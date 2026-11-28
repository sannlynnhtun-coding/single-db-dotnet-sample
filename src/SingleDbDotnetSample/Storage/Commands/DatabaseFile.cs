namespace SingleDbDotnetSample.Storage.Commands;

internal static class DatabaseFile
{
    public static DbConnection CreateSqlConnection(DatabaseProvider provider, string path)
    {
        #region Build the connection string and select the ADO.NET provider

        path.EnsureDatabaseDirectory();

        var settings = new DbConnectionStringBuilder
        {
            ["Data Source"] = provider == DatabaseProvider.Turso
                ? path.Replace(Path.DirectorySeparatorChar, '/')
                : path
        };

        return provider switch
        {
            DatabaseProvider.Turso => new TursoConnection(settings.ConnectionString),
            DatabaseProvider.Sqlite => new SqliteConnection(settings.ConnectionString),
            DatabaseProvider.DuckDb => new DuckDBConnection(settings.ConnectionString),
            _ => throw new ArgumentOutOfRangeException(nameof(provider))
        };

        #endregion
    }

    public static LiteDatabase OpenLiteDb(string path, BsonMapper? mapper = null)
    {
        #region Open the document database at the requested file path

        path.EnsureDatabaseDirectory();

        return new LiteDatabase(new ConnectionString
        {
            Filename = path
        }, mapper);

        #endregion
    }
}
