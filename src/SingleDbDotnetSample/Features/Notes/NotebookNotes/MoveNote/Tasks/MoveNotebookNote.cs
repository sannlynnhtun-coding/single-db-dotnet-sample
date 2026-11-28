namespace SingleDbDotnetSample.Features.Notes.NotebookNotes.MoveNote.Tasks;

internal static class MoveNotebookNote
{
    public static Result<MoveNotebookNoteCommand> Move(SampleDatabase database, MoveNotebookNoteCommand command)
    {
        #region Validate existing records and move the assignment in one transaction

        return database.InTransaction(active =>
        {
            var notebooks = active.CreateStore(SampleTable.Notebooks);
            if (notebooks.Find(command.SourceId) is null)
            {
                return Result<MoveNotebookNoteCommand>.Failure(
                    new Error("notebooks.missing", $"Source notebook {command.SourceId} was not found."));
            }

            if (notebooks.Find(command.DestinationId) is null)
            {
                return Result<MoveNotebookNoteCommand>.Failure(
                    new Error("notebooks.missing", $"Destination notebook {command.DestinationId} was not found."));
            }

            var notes = active.CreateStore(SampleTable.Notes);
            if (notes.Find(command.NoteId) is null)
            {
                return Result<MoveNotebookNoteCommand>.Failure(
                    new Error("notes.missing", $"Note {command.NoteId} was not found."));
            }

            var assignments = new NotebookAssignments(active);
            var moved = assignments.Move(command.SourceId, command.DestinationId, command.NoteId);
            if (!moved)
            {
                return Result<MoveNotebookNoteCommand>.Failure(new Error(
                    "notebooks.assignment_missing",
                    $"Note {command.NoteId} is not assigned to notebook {command.SourceId}."));
            }

            return Result<MoveNotebookNoteCommand>.Success(command);
        });

        #endregion
    }
}
