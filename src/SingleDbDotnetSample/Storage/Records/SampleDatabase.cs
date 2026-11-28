namespace SingleDbDotnetSample.Storage.Records;

internal sealed record SampleDatabase(DatabaseProvider Provider, DatabaseClient Client)
{
    #region Compose stores and share the transaction-scoped client

    public ISampleStore CreateStore(SampleTable table) => Provider == DatabaseProvider.LiteDb
        ? new LiteDbSampleStore(Client, table)
        : new SqlSampleStore(Client, table);

    public Result<T> InTransaction<T>(Func<SampleDatabase, Result<T>> work) where T : class =>
        Client.InTransaction(active =>
        {
            var scope = this with
            {
                Client = active
            };

            NoteNotebookSchema.Ensure(scope);

            return work(scope);
        }, result => result.IsSuccess);

    #endregion
}
