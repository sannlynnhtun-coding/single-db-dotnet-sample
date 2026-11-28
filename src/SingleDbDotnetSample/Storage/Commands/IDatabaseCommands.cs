namespace SingleDbDotnetSample.Storage.Commands;

internal interface IDatabaseCommands
{
    #region Execute and query using the selected engine

    IReadOnlyList<T> Query<T>(string command, object? parameters);

    int Execute(string command, object? parameters);

    T InTransaction<T>(Func<IDatabaseCommands, T> work, Func<T, bool> shouldCommit);

    #endregion
}
