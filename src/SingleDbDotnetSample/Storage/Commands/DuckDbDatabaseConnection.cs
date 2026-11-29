namespace SingleDbDotnetSample.Storage.Commands;

internal static class DuckDbDatabaseConnection
{
    #region Create the DuckDB connection

    public static DbConnection Create(string path) =>
        new DuckDBConnection(DatabaseFile.CreateSqlConnectionString(path));

    #endregion
}
