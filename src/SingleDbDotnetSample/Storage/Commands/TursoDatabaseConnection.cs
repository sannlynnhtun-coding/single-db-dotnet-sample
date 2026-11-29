namespace SingleDbDotnetSample.Storage.Commands;

internal static class TursoDatabaseConnection
{
    #region Create the Turso connection with native path separators

    public static DbConnection Create(string path)
    {
        var normalizedPath = path.Replace(Path.DirectorySeparatorChar, '/');

        return new TursoConnection(DatabaseFile.CreateSqlConnectionString(normalizedPath));
    }

    #endregion
}
