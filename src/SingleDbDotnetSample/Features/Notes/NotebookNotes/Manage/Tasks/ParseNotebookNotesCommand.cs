namespace SingleDbDotnetSample.Features.Notes.NotebookNotes.Manage.Tasks;

internal sealed record NotebookNotesCommand(int NotebookId, int? NoteId);

internal static class ParseNotebookNotesCommand
{
    public static Result<NotebookNotesCommand> Parse(string[] args)
    {
        #region Require positive IDs and the right number of arguments

        var assigns = string.Equals(args[0], "assign", StringComparison.OrdinalIgnoreCase);
        if (args.Length != (assigns ? 3 : 2) ||
            !int.TryParse(args[1], out var notebookId) || notebookId <= 0)
        {
            return Invalid();
        }

        if (!assigns)
        {
            return Result<NotebookNotesCommand>.Success(new NotebookNotesCommand(notebookId, null));
        }

        if (!int.TryParse(args[2], out var noteId) || noteId <= 0)
        {
            return Invalid();
        }

        return Result<NotebookNotesCommand>.Success(new NotebookNotesCommand(notebookId, noteId));

        #endregion
    }

    #region Report the accepted forms

    private static Result<NotebookNotesCommand> Invalid() =>
        Result<NotebookNotesCommand>.Failure(new Error(
            "notebooks.usage",
            "Use notebooks notes <notebook-id> or notebooks assign <notebook-id> <note-id> with positive IDs."));

    #endregion
}
