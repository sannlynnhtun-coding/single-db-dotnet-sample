namespace SingleDbDotnetSample.Features.Notes.NoteSample.ListWithNotebooks;

internal static class NotesWithNotebooksWorkflow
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

        if (args.Length != 2)
        {
            Console.Error.WriteLine("Run: notes.usage: The list-with-notebooks command takes no additional arguments.");

            return 2;
        }

        #endregion

        #region Read and display every note with its notebook status

        var listed = ListNotesWithNotebooks.List(database.Value);
        if (listed.IsFailure)
        {
            Console.Error.WriteLine($"Run: {listed.Error.Code}: {listed.Error.Message}");

            return 1;
        }

        Console.Error.WriteLine($"Run: Read {listed.Value.Count} note(s) with notebook details.");
        if (listed.Value.Count == 0)
        {
            Console.WriteLine("No notes.");
        }

        foreach (var note in listed.Value)
        {
            var notebook = note.NotebookTitle is null ? "unassigned" : $"notebook: {note.NotebookTitle}";
            Console.WriteLine($"{note.Id}: {note.Text} ({notebook})");
        }

        return 0;

        #endregion
    }
}
