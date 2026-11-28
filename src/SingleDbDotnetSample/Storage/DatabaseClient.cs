namespace SingleDbDotnetSample.Storage;

public sealed class DatabaseClient
{
    private readonly IDatabaseCommands commands;

    private DatabaseClient(IDatabaseCommands commands)
    {
        this.commands = commands;
    }

    public DatabaseClient(DatabaseProvider provider, string databasePath)
    {
        #region Select the command strategy for this database file

        var path = Path.GetFullPath(databasePath);
        commands = provider switch
        {
            DatabaseProvider.Turso or DatabaseProvider.Sqlite or DatabaseProvider.DuckDb =>
                new SqlDatabaseCommands(provider, path),
            DatabaseProvider.LiteDb => new LiteDbDatabaseCommands(path),
            _ => throw new ArgumentOutOfRangeException(nameof(provider))
        };

        #endregion
    }

    #region Execute caller-supplied commands

    public IReadOnlyList<T> Query<T>(string command, object? parameters = null) =>
        commands.Query<T>(command, parameters);

    public int Execute(string command, object? parameters = null) =>
        commands.Execute(command, parameters);

    #endregion

    internal T InTransaction<T>(Func<DatabaseClient, T> work, Func<T, bool> shouldCommit) =>
        commands.InTransaction(active => work(new DatabaseClient(active)), shouldCommit);

    public void InsertDocument<T>(string collection, T document) where T : class
    {
        #region Insert through LiteDB's typed collection API

        if (commands is not LiteDbDatabaseCommands liteDb)
        {
            throw new NotSupportedException("Use Execute with an INSERT statement for SQL databases.");
        }

        liteDb.InsertDocument(collection, document);

        #endregion
    }

    internal void UpsertDocument<T>(string collection, T document) where T : class
    {
        #region Upsert a document through LiteDB

        if (commands is not LiteDbDatabaseCommands liteDb)
        {
            throw new NotSupportedException("Use Execute with an upsert statement for SQL databases.");
        }

        liteDb.UpsertDocument(collection, document);

        #endregion
    }
}
