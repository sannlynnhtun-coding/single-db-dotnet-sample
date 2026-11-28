namespace SingleDbDotnetSample.Tests;

internal sealed class TestDirectory : IDisposable
{
    #region Create and clean up an isolated test directory

    public string Path { get; } = Directory.CreateTempSubdirectory("single-db-tests-").FullName;

    public void Dispose()
    {
        Directory.Delete(Path, recursive: true);
    }

    #endregion
}
