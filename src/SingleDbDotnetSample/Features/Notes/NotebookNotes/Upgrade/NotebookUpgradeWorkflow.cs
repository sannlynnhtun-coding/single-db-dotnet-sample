namespace SingleDbDotnetSample.Features.Notes.NotebookNotes.Upgrade;

internal static class NotebookUpgradeWorkflow
{
    public static int Run(string[] args)
    {
        #region Select the sample database and validate the arguments

        var database = SampleStoreFactory.Select(args[0], "data");
        if (database.IsFailure)
        {
            Console.Error.WriteLine($"Run: {database.Error.Code}: {database.Error.Message}");

            return 2;
        }

        if (args.Length != 2)
        {
            Console.Error.WriteLine("Run: database.usage: The upgrade command takes no additional arguments.");

            return 2;
        }

        #endregion

        #region Upgrade the database and report the committed outcome

        Console.Error.WriteLine($"Run: Checking the notebook schema for {args[0].ToLowerInvariant()}.");
        NotebookDatabaseUpgrade.Upgrade(database.Value);

        Console.WriteLine("Notebook database is up to date.");

        return 0;

        #endregion
    }
}
