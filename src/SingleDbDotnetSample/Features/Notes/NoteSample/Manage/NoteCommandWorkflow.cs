namespace SingleDbDotnetSample.Features.Notes.NoteSample.Manage;

internal static class NoteCommandWorkflow
{
    public static int Run(string[] args)
    {
        #region Select the database strategy

        var selection = NotesDbContext.Open(args[0]);
        if (selection.IsFailure)
        {
            Console.Error.WriteLine($"Run: {selection.Error.Code}: {selection.Error.Message}");

            return 2;
        }

        #endregion

        #region Validate the command before opening the database

        var parsed = ParseNoteCommand.Parse(args);
        if (parsed.IsFailure)
        {
            Console.Error.WriteLine($"Run: {parsed.Error.Code}: {parsed.Error.Message}");

            return 2;
        }

        var command = parsed.Value;
        Console.Error.WriteLine($"Run: {command.Action} using {args[0].ToLowerInvariant()}.");

        #endregion

        #region Execute the command and display its outcome

        var applied = ApplyNoteCommand.Apply(selection.Value.Notes, command);
        if (applied.IsFailure)
        {
            Console.Error.WriteLine($"Run: {applied.Error.Code}: {applied.Error.Message}");

            return 1;
        }

        if (command.Action == NoteAction.Delete)
        {
            Console.WriteLine($"Deleted note {command.Id}.");
        }
        else if (command.Action == NoteAction.List && applied.Value.Count == 0)
        {
            Console.WriteLine("No notes.");
        }

        foreach (var note in applied.Value)
        {
            Console.WriteLine($"{note.Id}: {note.Text}");
        }

        return 0;

        #endregion
    }
}
