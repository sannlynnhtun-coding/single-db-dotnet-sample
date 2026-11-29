namespace SingleDbDotnetSample;

internal interface IDbProvider
{
    DbConnection CreateConnection();
}

#region Create a connection for the selected provider

internal sealed class TursoProvider(string path) : IDbProvider
{
    public DbConnection CreateConnection() =>
        new TursoConnection(ConnectionString.ForFile(path.Replace('\\', '/')));
}

internal sealed class SqliteProvider(string path) : IDbProvider
{
    public DbConnection CreateConnection() =>
        new SqliteConnection(ConnectionString.ForFile(path));
}

internal sealed class DuckDbProvider(string path) : IDbProvider
{
    public DbConnection CreateConnection() =>
        new DuckDBConnection(ConnectionString.ForFile(path));
}

internal static class ConnectionString
{
    public static string ForFile(string path) => new DbConnectionStringBuilder
    {
        ["Data Source"] = path
    }.ConnectionString;
}

#endregion
