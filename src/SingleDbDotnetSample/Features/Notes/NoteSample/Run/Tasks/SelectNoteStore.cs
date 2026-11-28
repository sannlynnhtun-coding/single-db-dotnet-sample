namespace SingleDbDotnetSample.Features.Notes.NoteSample.Run.Tasks;

internal static class SelectNoteStore
{
    public static Result<SampleDatabase> Select(string[] args)
    {
        #region Validate the provider argument

        if (args.Length != 1)
        {
            return Result<SampleDatabase>.Failure(new Error("provider.usage", "Supply exactly one database provider."));
        }

        return SampleStoreFactory.Select(args[0], "data");

        #endregion
    }
}
