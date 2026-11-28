namespace SingleDbDotnetSample.Storage;

internal sealed record SampleDatabase(DatabaseProvider Provider, DatabaseClient Client)
{
    #region Compose stores and share the transaction-scoped client

    public ISampleStore CreateStore(SampleTable table) => Provider == DatabaseProvider.LiteDb
        ? new LiteDbSampleStore(Client, table)
        : new SqlSampleStore(Client, table);

    public T InTransaction<T>(Func<SampleDatabase, T> work) =>
        Client.InTransaction(active => work(this with
        {
            Client = active
        }));

    #endregion
}
