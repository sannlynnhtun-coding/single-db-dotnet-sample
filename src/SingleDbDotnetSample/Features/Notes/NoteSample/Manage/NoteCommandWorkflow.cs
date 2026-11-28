namespace SingleDbDotnetSample.Features.Notes.NoteSample.Manage;

internal static class NoteCommandWorkflow
{
    public static int Run(string[] args)
    {
        #region Select the database strategy

        var table = string.Equals(args[1], "notebooks", StringComparison.OrdinalIgnoreCase)
            ? SampleTable.Notebooks
            : SampleTable.Notes;

        var selection = SampleStoreFactory.Select(args[0], "data");
        if (selection.IsFailure)
        {
            Console.Error.WriteLine($"Run: {selection.Error.Code}: {selection.Error.Message}");

            return 2;
        }

        #endregion

        #region Validate the command before opening the database

        var actionArgs = table == SampleTable.Notebooks ? args[2..] : args[1..];
        var parsed = ParseNoteCommand.Parse(actionArgs, table);
        if (parsed.IsFailure)
        {
            Console.Error.WriteLine($"Run: {parsed.Error.Code}: {parsed.Error.Message}");

            return 2;
        }

        var command = parsed.Value;
        Console.Error.WriteLine($"Run: {command.Action} using {args[0].ToLowerInvariant()}.");

        #endregion

        #region Execute the command and display its outcome

        var applied = ApplyNoteCommand.Apply(selection.Value, table, command);
        if (applied.IsFailure)
        {
            Console.Error.WriteLine($"Run: {applied.Error.Code}: {applied.Error.Message}");

            return 1;
        }

        if (command.Action == NoteAction.Delete)
        {
            Console.WriteLine($"Deleted {table.ItemName} {command.Id}.");
        }
        else if (applied.Value.Count == 0)
        {
            var label = command.Action == NoteAction.ListUnassigned ? "unassigned notes" : table.Name;
            Console.WriteLine($"No {label}.");
        }

        foreach (var note in applied.Value)
        {
            Console.WriteLine($"{note.Id}: {note.Text}");
        }

        return 0;

        #endregion
    }
}
