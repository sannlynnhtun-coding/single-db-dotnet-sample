namespace SingleDbDotnetSample.Features.Notes.NotebookNotes.Manage;

internal static class NotebookNotesWorkflow
{
    public static int Run(string[] args)
    {
        #region Select the provider

        var database = SampleStoreFactory.Select(args[0], "data");
        if (database.IsFailure)
        {
            Console.Error.WriteLine($"Run: {database.Error.Code}: {database.Error.Message}");

            return 2;
        }

        #endregion

        #region Validate the notebook command

        var parsed = ParseNotebookNotesCommand.Parse(args[2..]);
        if (parsed.IsFailure)
        {
            Console.Error.WriteLine($"Run: {parsed.Error.Code}: {parsed.Error.Message}");

            return 2;
        }

        var command = parsed.Value;
        Console.Error.WriteLine($"Run: {args[2].ToLowerInvariant()} for notebook {command.NotebookId}.");

        #endregion

        #region Execute the command and display the result

        var applied = ApplyNotebookNotesCommand.Apply(database.Value, command);
        if (applied.IsFailure)
        {
            Console.Error.WriteLine($"Run: {applied.Error.Code}: {applied.Error.Message}");

            return 1;
        }

        if (command.NoteId is int noteId)
        {
            var message = command.IsUnassign
                ? $"Unassigned note {noteId} from notebook {command.NotebookId}."
                : $"Assigned note {noteId} to notebook {command.NotebookId}.";

            Console.WriteLine(message);
        }
        else if (applied.Value.Count == 0)
        {
            Console.WriteLine($"No notes in notebook {command.NotebookId}.");
        }

        foreach (var note in applied.Value)
        {
            Console.WriteLine($"{note.Id}: {note.Text}");
        }

        return 0;

        #endregion
    }
}
