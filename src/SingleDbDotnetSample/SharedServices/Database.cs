namespace SingleDbDotnetSample.SharedServices;

internal sealed class Database(IDbProvider provider)
{
    public bool SupportsNotebookForeignKey => provider.SupportsNotebookForeignKey;

    #region Query records and execute writes

    public IReadOnlyList<T> Query<T>(string sql, object? parameters = null)
    {
        using var connection = provider.CreateConnection();

        return connection.Query<T>(sql, parameters).AsList();
    }

    public int Execute(string sql, object? parameters = null)
    {
        using var connection = provider.CreateConnection();

        return connection.Execute(sql, parameters);
    }

    #endregion

    public void InTransaction(Action<DbConnection, DbTransaction> work)
    {
        #region Run all writes on the same connection and commit together

        using var connection = provider.CreateConnection();
        connection.Open();

        using var transaction = connection.BeginTransaction();
        work(connection, transaction);

        transaction.Commit();

        #endregion
    }
}
