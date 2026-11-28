namespace SingleDbDotnetSample.Features.Notes.NoteSample.Run.Tasks;

internal static class SaveSampleNote
{
    public static Result<IReadOnlyList<SampleRecord>> Save(ISampleStore store)
    {
        #region Save and verify the sample note

        var sample = new SampleRecord(1, "A note from the single database sample.");

        var notes = store.SaveAndList(sample);
        if (!notes.Contains(sample))
        {
            return Result<IReadOnlyList<SampleRecord>>.Failure(
                new Error("notes.missing", "The saved sample note did not appear in the database query."));
        }

        return Result<IReadOnlyList<SampleRecord>>.Success(notes);

        #endregion
    }
}
