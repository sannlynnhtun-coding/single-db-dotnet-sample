namespace SingleDbDotnetSample.Features.Notes.NotebookNotes.CreateNote.Tasks;

internal static class CreateNotebookNote
{
    public static Result<SampleRecord> Create(SampleDatabase database, CreateNotebookNoteCommand command)
    {
        #region Create the note and assignment in one DatabaseClient transaction

        return database.InTransaction(active =>
        {
            var notebook = active.CreateStore(SampleTable.Notebooks).Find(command.NotebookId);
            if (notebook is null)
            {
                return Result<SampleRecord>.Failure(
                    new Error("notebooks.missing", $"Notebook {command.NotebookId} was not found."));
            }

            var notes = active.CreateStore(SampleTable.Notes);
            if (!notes.Add(command.Note))
            {
                return Result<SampleRecord>.Failure(
                    new Error("notes.conflict", $"Note {command.Note.Id} already exists."));
            }

            var assignments = new NotebookAssignments(active);
            assignments.Assign(command.NotebookId, command.Note.Id);

            return Result<SampleRecord>.Success(command.Note);
        });

        #endregion
    }
}
