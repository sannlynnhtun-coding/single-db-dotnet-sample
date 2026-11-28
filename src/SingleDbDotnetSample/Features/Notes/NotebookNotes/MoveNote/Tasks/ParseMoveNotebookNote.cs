namespace SingleDbDotnetSample.Features.Notes.NotebookNotes.MoveNote.Tasks;

internal sealed record MoveNotebookNoteCommand(int SourceId, int DestinationId, int NoteId);

internal static class ParseMoveNotebookNote
{
    public static Result<MoveNotebookNoteCommand> Parse(string[] args)
    {
        #region Validate the IDs before opening the database

        if (args.Length != 3 ||
            !int.TryParse(args[0], out var sourceId) || sourceId <= 0 ||
            !int.TryParse(args[1], out var destinationId) || destinationId <= 0 ||
            !int.TryParse(args[2], out var noteId) || noteId <= 0)
        {
            return Result<MoveNotebookNoteCommand>.Failure(new Error(
                "notebooks.usage",
                "Use notebooks move <source-notebook-id> <destination-notebook-id> <note-id> with positive IDs."));
        }

        if (sourceId == destinationId)
        {
            return Result<MoveNotebookNoteCommand>.Failure(new Error(
                "notebooks.usage",
                "The source and destination notebook IDs must be different."));
        }

        return Result<MoveNotebookNoteCommand>.Success(new MoveNotebookNoteCommand(sourceId, destinationId, noteId));

        #endregion
    }
}
