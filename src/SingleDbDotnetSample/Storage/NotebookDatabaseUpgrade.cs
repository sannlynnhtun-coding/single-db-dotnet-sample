namespace SingleDbDotnetSample.Storage;

public static class NotebookDatabaseUpgrade
{
    #region Upgrade the notebook sample before exposing a client for direct writes

    public static DatabaseClient Upgrade(DatabaseProvider provider, string databasePath) =>
        Upgrade(new SampleDatabase(provider, new DatabaseClient(provider, databasePath)));

    internal static DatabaseClient Upgrade(SampleDatabase database) =>
        database.Client.InTransaction(active =>
        {
            NoteNotebookSchema.Ensure(database with
            {
                Client = active
            });

            return database.Client;
        }, _ => true);

    #endregion
}
