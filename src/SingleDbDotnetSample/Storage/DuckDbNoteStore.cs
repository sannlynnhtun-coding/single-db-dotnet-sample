namespace SingleDbDotnetSample.Storage;

internal sealed class DuckDbNoteStore(string path) : SqlNoteStore(path)
{
    #region Create the DuckDB connection

    protected override DbConnection CreateConnection(string connectionString) => new DuckDBConnection(connectionString);

    #endregion
}
