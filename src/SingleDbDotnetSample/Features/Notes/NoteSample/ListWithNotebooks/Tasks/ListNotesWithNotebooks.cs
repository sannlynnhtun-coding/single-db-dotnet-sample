namespace SingleDbDotnetSample.Features.Notes.NoteSample.ListWithNotebooks.Tasks;

internal static class ListNotesWithNotebooks
{
    #region Read notes and their notebook data in one DatabaseClient transaction

    public static Result<IReadOnlyList<NoteWithNotebook>> List(SampleDatabase database) =>
        database.InTransaction(active =>
            Result<IReadOnlyList<NoteWithNotebook>>.Success(NoteNotebookQueries.List(active)));

    #endregion
}
