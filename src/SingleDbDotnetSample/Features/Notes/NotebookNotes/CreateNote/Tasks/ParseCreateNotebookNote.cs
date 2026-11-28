namespace SingleDbDotnetSample.Features.Notes.NotebookNotes.CreateNote.Tasks;

internal sealed record CreateNotebookNoteCommand(int NotebookId, SampleRecord Note);

internal static class ParseCreateNotebookNote
{
    public static Result<CreateNotebookNoteCommand> Parse(string[] args)
    {
        #region Validate the arguments before opening the database

        if (args.Length != 3 ||
            !int.TryParse(args[0], out var notebookId) || notebookId <= 0 ||
            !int.TryParse(args[1], out var noteId) || noteId <= 0 ||
            string.IsNullOrWhiteSpace(args[2]))
        {
            return Result<CreateNotebookNoteCommand>.Failure(new Error(
                "notebooks.usage",
                "Use notebooks create-note <notebook-id> <note-id> <quoted text> with positive IDs and nonblank text."));
        }

        var note = new SampleRecord(noteId, args[2]);

        return Result<CreateNotebookNoteCommand>.Success(new CreateNotebookNoteCommand(notebookId, note));

        #endregion
    }
}
