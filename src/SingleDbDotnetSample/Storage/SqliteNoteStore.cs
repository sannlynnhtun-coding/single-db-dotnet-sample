namespace SingleDbDotnetSample.Storage;

internal sealed class SqliteNoteStore(string path) : SqlNoteStore(path)
{
    #region Create the SQLite connection

    protected override DbConnection CreateConnection(string connectionString) => new SqliteConnection(connectionString);

    #endregion
}
