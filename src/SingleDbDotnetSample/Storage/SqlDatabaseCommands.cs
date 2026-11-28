namespace SingleDbDotnetSample.Storage;

internal sealed class SqlDatabaseCommands(DatabaseProvider provider, string path) : IDatabaseCommands
{
    public IReadOnlyList<T> Query<T>(string command, object? parameters)
    {
        #region Buffer the results before disposing the connection

        using var connection = DatabaseFile.CreateSqlConnection(provider, path);

        return connection.Query<T>(command, parameters).AsList();

        #endregion
    }

    public int Execute(string command, object? parameters)
    {
        #region Execute the command with Dapper parameters

        using var connection = DatabaseFile.CreateSqlConnection(provider, path);

        return connection.Execute(command, parameters);

        #endregion
    }
}
