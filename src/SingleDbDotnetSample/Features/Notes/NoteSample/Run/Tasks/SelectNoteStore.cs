namespace SingleDbDotnetSample.Features.Notes.NoteSample.Run.Tasks;

internal static class SelectNoteStore
{
    public static Result<ISampleStore> Select(string[] args, SampleTable? table = null)
    {
        #region Validate the provider argument

        if (args.Length != 1)
        {
            return Result<ISampleStore>.Failure(new Error("provider.usage", "Supply exactly one database provider."));
        }

        return SampleStoreFactory.Select(args[0], "data", table ?? SampleTable.Notes);

        #endregion
    }
}
