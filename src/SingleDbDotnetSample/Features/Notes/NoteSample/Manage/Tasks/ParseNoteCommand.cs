namespace SingleDbDotnetSample.Features.Notes.NoteSample.Manage.Tasks;

internal enum NoteAction
{
    Create,
    Get,
    List,
    Update,
    Delete
}

internal sealed record NoteCommand(NoteAction Action, int Id = 0, string? Text = null);

internal static class ParseNoteCommand
{
    public static Result<NoteCommand> Parse(string[] args)
    {
        #region Resolve and validate the action

        NoteAction? action = args[1].ToLowerInvariant() switch
        {
            "create" => NoteAction.Create,
            "get" => NoteAction.Get,
            "list" => NoteAction.List,
            "update" => NoteAction.Update,
            "delete" => NoteAction.Delete,
            _ => null
        };

        if (action is null)
        {
            return Invalid("Choose create, get, list, update, or delete.");
        }

        if (action == NoteAction.List)
        {
            return args.Length == 2
                ? Result<NoteCommand>.Success(new NoteCommand(NoteAction.List))
                : Invalid("The list command takes no additional arguments.");
        }

        #endregion

        #region Validate the ID and note text

        var needsText = action is NoteAction.Create or NoteAction.Update;
        if (args.Length != (needsText ? 4 : 3))
        {
            return Invalid(needsText ? "Supply an ID and quoted note text." : "Supply a note ID.");
        }

        if (!int.TryParse(args[2], out var id) || id <= 0)
        {
            return Invalid("The note ID must be a positive 32-bit integer.");
        }

        var text = needsText ? args[3] : null;
        if (needsText && string.IsNullOrWhiteSpace(text))
        {
            return Invalid("The note text must contain a non-whitespace character.");
        }

        return Result<NoteCommand>.Success(new NoteCommand(action.Value, id, text));

        #endregion
    }

    #region Report invalid command arguments

    private static Result<NoteCommand> Invalid(string message) =>
        Result<NoteCommand>.Failure(new Error("notes.usage", message));

    #endregion
}
