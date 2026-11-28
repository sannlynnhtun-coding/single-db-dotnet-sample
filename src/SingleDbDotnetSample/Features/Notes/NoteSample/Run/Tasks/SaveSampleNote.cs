namespace SingleDbDotnetSample.Features.Notes.NoteSample.Run.Tasks;

internal static class SaveSampleNote
{
    public static Result<IReadOnlyList<Note>> Save(INoteStore store)
    {
        #region Save and verify the sample note

        Directory.CreateDirectory("data");
        var sample = new Note(1, "A note from the single database sample.");

        var notes = store.SaveAndList(sample);
        if (!notes.Contains(sample))
        {
            return Result<IReadOnlyList<Note>>.Failure(
                new Error("notes.missing", "The saved sample note did not appear in the database query."));
        }

        return Result<IReadOnlyList<Note>>.Success(notes);

        #endregion
    }
}
