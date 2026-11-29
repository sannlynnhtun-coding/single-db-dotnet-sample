namespace SingleDbDotnetSample.Storage.Commands;

internal static class DatabaseFile
{
    #region Build file-based SQL connection strings

    public static string CreateSqlConnectionString(string path)
    {
        path.EnsureDatabaseDirectory();

        var settings = new DbConnectionStringBuilder
        {
            ["Data Source"] = path
        };

        return settings.ConnectionString;
    }

    public static DbConnection CreateSqlConnection(DatabaseProvider provider, string path) => provider switch
    {
        DatabaseProvider.Sqlite => new SqliteConnection(CreateSqlConnectionString(path)),
        DatabaseProvider.DuckDb => new DuckDBConnection(CreateSqlConnectionString(path)),
        _ => throw new ArgumentOutOfRangeException(nameof(provider))
    };

    #endregion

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
