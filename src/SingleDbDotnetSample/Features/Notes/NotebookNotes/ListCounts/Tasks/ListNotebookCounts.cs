namespace SingleDbDotnetSample.Features.Notes.NotebookNotes.ListCounts.Tasks;

internal static class ListNotebookCounts
{
    #region Read notebook counts within one DatabaseClient transaction

    public static Result<IReadOnlyList<NotebookNoteCount>> List(SampleDatabase database) =>
        database.InTransaction(active =>
            Result<IReadOnlyList<NotebookNoteCount>>.Success(NotebookCountQueries.List(active)));

    #endregion
}
