namespace SingleDbDotnetSample.Features.Notes.NotebookNotes.CreateNote;

internal static class CreateNotebookNoteWorkflow
{
    public static int Run(string[] args)
    {
        #region Select the database provider

        var database = SampleStoreFactory.Select(args[0], "data");
        if (database.IsFailure)
        {
            Console.Error.WriteLine($"Run: {database.Error.Code}: {database.Error.Message}");

            return 2;
        }

        #endregion

        #region Validate the notebook ID, note ID, and text

        var parsed = ParseCreateNotebookNote.Parse(args[3..]);
        if (parsed.IsFailure)
        {
            Console.Error.WriteLine($"Run: {parsed.Error.Code}: {parsed.Error.Message}");

            return 2;
        }

        var command = parsed.Value;
        Console.Error.WriteLine($"Run: Creating note {command.Note.Id} in notebook {command.NotebookId}.");

        #endregion

        #region Create the note and display the committed result

        var created = CreateNotebookNote.Create(database.Value, command);
        if (created.IsFailure)
        {
            Console.Error.WriteLine($"Run: {created.Error.Code}: {created.Error.Message}");

            return 1;
        }

        Console.WriteLine($"Created note {created.Value.Id} in notebook {command.NotebookId}.");
        Console.WriteLine($"{created.Value.Id}: {created.Value.Text}");

        return 0;

        #endregion
    }
}
