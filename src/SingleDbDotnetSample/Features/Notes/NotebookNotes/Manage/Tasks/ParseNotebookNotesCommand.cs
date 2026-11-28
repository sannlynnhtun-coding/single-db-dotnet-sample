namespace SingleDbDotnetSample.Features.Notes.NotebookNotes.Manage.Tasks;

internal sealed record NotebookNotesCommand(int NotebookId, int? NoteId, bool IsUnassign = false);

internal static class ParseNotebookNotesCommand
{
    public static Result<NotebookNotesCommand> Parse(string[] args)
    {
        #region Require positive IDs and the right number of arguments

        var listsNotes = string.Equals(args[0], "notes", StringComparison.OrdinalIgnoreCase);
        if (args.Length != (listsNotes ? 2 : 3) ||
            !int.TryParse(args[1], out var notebookId) || notebookId <= 0)
        {
            return Invalid();
        }

        if (listsNotes)
        {
            return Result<NotebookNotesCommand>.Success(new NotebookNotesCommand(notebookId, null));
        }

        if (!int.TryParse(args[2], out var noteId) || noteId <= 0)
        {
            return Invalid();
        }

        var isUnassign = string.Equals(args[0], "unassign", StringComparison.OrdinalIgnoreCase);

        return Result<NotebookNotesCommand>.Success(new NotebookNotesCommand(notebookId, noteId, isUnassign));

        #endregion
    }

    #region Report the accepted forms

    private static Result<NotebookNotesCommand> Invalid() =>
        Result<NotebookNotesCommand>.Failure(new Error(
            "notebooks.usage",
            "Use notebooks notes <notebook-id> or notebooks <assign|unassign> <notebook-id> <note-id> with positive IDs."));

    #endregion
}
