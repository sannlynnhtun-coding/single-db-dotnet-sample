namespace SingleDbDotnetSample.Features.Notes.NoteSample.Manage.Tasks;

internal enum NoteAction
{
    Create,
    Get,
    List,
    ListUnassigned,
    Update,
    Delete
}

internal sealed record NoteCommand(NoteAction Action, int Id = 0, string? Text = null);

internal static class ParseNoteCommand
{
    public static Result<NoteCommand> Parse(string[] args, SampleTable table)
    {
        #region Resolve and validate the action

        NoteAction? action = args.FirstOrDefault()?.ToLowerInvariant() switch
        {
            "create" => NoteAction.Create,
            "get" => NoteAction.Get,
            "list" => NoteAction.List,
            "list-unassigned" when table == SampleTable.Notes => NoteAction.ListUnassigned,
            "update" => NoteAction.Update,
            "delete" => NoteAction.Delete,
            _ => null
        };

        if (action is null)
        {
            return Invalid(table, table == SampleTable.Notes
                ? "Choose create, get, list, list-unassigned, list-with-notebooks, update, or delete."
                : "Choose create, get, list, update, or delete.");
        }

        if (action is NoteAction.List or NoteAction.ListUnassigned)
        {
            var commandName = action == NoteAction.List ? "list" : "list-unassigned";

            return args.Length == 1
                ? Result<NoteCommand>.Success(new NoteCommand(action.Value))
                : Invalid(table, $"The {commandName} command takes no additional arguments.");
        }

        #endregion

        #region Validate the ID and note text

        var needsText = action is NoteAction.Create or NoteAction.Update;
        if (args.Length != (needsText ? 3 : 2))
        {
            return Invalid(table, needsText ? $"Supply an ID and quoted {table.ItemName} {table.ValueColumn}." : $"Supply a {table.ItemName} ID.");
        }

        if (!int.TryParse(args[1], out var id) || id <= 0)
        {
            return Invalid(table, $"The {table.ItemName} ID must be a positive 32-bit integer.");
        }

        var text = needsText ? args[2] : null;
        if (needsText && string.IsNullOrWhiteSpace(text))
        {
            return Invalid(table, $"The {table.ItemName} {table.ValueColumn} must contain a non-whitespace character.");
        }

        return Result<NoteCommand>.Success(new NoteCommand(action.Value, id, text));

        #endregion
    }

    #region Report invalid command arguments

    private static Result<NoteCommand> Invalid(SampleTable table, string message) =>
        Result<NoteCommand>.Failure(new Error($"{table.Name}.usage", message));

    #endregion
}
