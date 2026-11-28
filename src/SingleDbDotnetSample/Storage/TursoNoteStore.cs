namespace SingleDbDotnetSample.Storage;

internal sealed class TursoNoteStore(string path)
    : SqlNoteStore(Path.GetFullPath(path).Replace(Path.DirectorySeparatorChar, '/'))
{
    #region Create the Turso connection

    protected override DbConnection CreateConnection(string connectionString) => new TursoConnection(connectionString);

    #endregion
}
