namespace SingleDbDotnetSample.SharedServices;

internal interface IDbProvider
{
    DbConnection CreateConnection();

    bool SupportsNotebookForeignKey => true;
}

#region Create a connection for the selected provider

internal sealed class TursoProvider(string path) : IDbProvider
{
    public DbConnection CreateConnection() =>
        new TursoConnection(ConnectionString.ForFile(path.Replace('\\', '/'), enforceForeignKeys: true));
}

internal sealed class SqliteProvider(string path) : IDbProvider
{
    public DbConnection CreateConnection() =>
        new SqliteConnection(ConnectionString.ForFile(path, enforceForeignKeys: true));
}

internal sealed class DuckDbProvider(string path) : IDbProvider
{
    public bool SupportsNotebookForeignKey => false;

    public DbConnection CreateConnection() =>
        new DuckDBConnection(ConnectionString.ForFile(path));
}

internal static class ConnectionString
{
    public static string ForFile(string path, bool enforceForeignKeys = false)
    {
        var settings = new DbConnectionStringBuilder
        {
            ["Data Source"] = path
        };

        if (enforceForeignKeys)
        {
            settings["Foreign Keys"] = true;
        }

        return settings.ConnectionString;
    }
}

#endregion
