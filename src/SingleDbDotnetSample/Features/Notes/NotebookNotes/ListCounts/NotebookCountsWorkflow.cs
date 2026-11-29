namespace SingleDbDotnetSample.Features.Notes.NotebookNotes.ListCounts;

internal static class NotebookCountsWorkflow
{
    public static int Run(string[] args)
    {
        #region Select the database and validate the command

        var database = SampleStoreFactory.Select(args[0], "data");
        if (database.IsFailure)
        {
            Console.Error.WriteLine($"Run: {database.Error.Code}: {database.Error.Message}");

            return 2;
        }

        if (args.Length != 3)
        {
            Console.Error.WriteLine("Run: notebooks.usage: The list-counts command takes no additional arguments.");

            return 2;
        }

        #endregion

        #region Read the counts and display every notebook

        var listed = NotebookCountQueries.List(database.Value);
        if (listed.IsFailure)
        {
            Console.Error.WriteLine($"Run: {listed.Error.Code}: {listed.Error.Message}");

            return 1;
        }

        Console.Error.WriteLine($"Run: Read counts for {listed.Value.Count} notebook(s).");
        if (listed.Value.Count == 0)
        {
            Console.WriteLine("No notebooks.");
        }

        foreach (var notebook in listed.Value)
        {
            Console.WriteLine($"{notebook.Id}: {notebook.Title} (notes: {notebook.NoteCount})");
        }

        return 0;

        #endregion
    }
}
