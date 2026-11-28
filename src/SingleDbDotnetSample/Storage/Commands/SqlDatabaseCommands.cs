namespace SingleDbDotnetSample.Storage.Commands;

internal sealed class SqlDatabaseCommands(
    DatabaseProvider provider,
    string path,
    DbTransaction? transaction = null) : IDatabaseCommands
{
    #region Run parameterized Dapper commands

    public IReadOnlyList<T> Query<T>(string command, object? parameters) =>
        UseConnection(connection => connection.Query<T>(command, parameters, transaction).AsList());

    public int Execute(string command, object? parameters) =>
        UseConnection(connection => connection.Execute(command, parameters, transaction));

    #endregion

    public T InTransaction<T>(Func<IDatabaseCommands, T> work, Func<T, bool> shouldCommit)
    {
        #region Open a connection for the entire transaction

        if (transaction is not null)
        {
            throw new InvalidOperationException("Nested database transactions are not supported.");
        }

        using var connection = DatabaseFile.CreateSqlConnection(provider, path);
        connection.Open();

        using var active = connection.BeginTransaction();
        var result = work(new SqlDatabaseCommands(provider, path, active));
        if (shouldCommit(result))
        {
            active.Commit();
        }

        return result;

        #endregion
    }

    private T UseConnection<T>(Func<DbConnection, T> work)
    {
        #region Reuse the active connection or open one for this command

        if (transaction is not null)
        {
            var active = transaction.Connection;
            if (active is null)
            {
                throw new InvalidOperationException("The database transaction has ended.");
            }

            return work(active);
        }

        using var connection = DatabaseFile.CreateSqlConnection(provider, path);

        return work(connection);

        #endregion
    }
}
