namespace SingleDbDotnetSample.Features.Notes.NotebookNotes.Manage.Tasks;

internal static class ApplyNotebookNotesCommand
{
    public static Result<IReadOnlyList<SampleRecord>> Apply(SampleDatabase database, NotebookNotesCommand command)
    {
        #region Read or change the relationship using a single transaction

        return database.InTransaction(active =>
        {
            var notebook = active.CreateStore(SampleTable.Notebooks).Find(command.NotebookId);
            if (notebook is null)
            {
                return Result<IReadOnlyList<SampleRecord>>.Failure(
                    new Error("notebooks.missing", $"Notebook {command.NotebookId} was not found."));
            }

            var assignments = new NotebookAssignments(active);
            if (command.NoteId is not int noteId)
            {
                var notes = assignments.ListNotes(command.NotebookId);

                return Result<IReadOnlyList<SampleRecord>>.Success(notes);
            }

            var note = active.CreateStore(SampleTable.Notes).Find(noteId);
            if (note is null)
            {
                return Result<IReadOnlyList<SampleRecord>>.Failure(
                    new Error("notes.missing", $"Note {noteId} was not found."));
            }

            if (command.IsUnassign)
            {
                var removed = assignments.Unassign(command.NotebookId, noteId);
                if (!removed)
                {
                    return Result<IReadOnlyList<SampleRecord>>.Failure(new Error(
                        "notebooks.assignment_missing",
                        $"Note {noteId} is not assigned to notebook {command.NotebookId}."));
                }
            }
            else
            {
                assignments.Assign(command.NotebookId, noteId);
            }

            return Result<IReadOnlyList<SampleRecord>>.Success([]);
        });

        #endregion
    }
}
