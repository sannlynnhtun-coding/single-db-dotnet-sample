namespace Shared;

public static class DevCode
{
    #region Create the database parent directory

    internal static void EnsureDatabaseDirectory(this string path)
    {
        var directory = Path.GetDirectoryName(path);
        if (directory is not null)
        {
            Directory.CreateDirectory(directory);
        }
    }

    #endregion
}
