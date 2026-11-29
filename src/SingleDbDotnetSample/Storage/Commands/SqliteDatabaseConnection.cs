namespace SingleDbDotnetSample.Storage.Commands;

internal static class SqliteDatabaseConnection
{
    #region Create the SQLite connection

    public static DbConnection Create(string path) =>
        new SqliteConnection(DatabaseFile.CreateSqlConnectionString(path));

    #endregion
}
