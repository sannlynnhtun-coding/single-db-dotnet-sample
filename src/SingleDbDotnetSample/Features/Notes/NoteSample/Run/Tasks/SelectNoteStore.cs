namespace SingleDbDotnetSample.Features.Notes.NoteSample.Run.Tasks;

internal static class SelectNoteStore
{
    public static Result<ISampleStore> Select(string[] args)
    {
        #region Validate the provider argument

        if (args.Length != 1)
        {
            return Result<ISampleStore>.Failure(new Error("provider.usage", "Supply exactly one database provider."));
        }

        var database = SampleStoreFactory.Select(args[0], "data");

        return database.IsFailure
            ? Result<ISampleStore>.Failure(database.Error)
            : Result<ISampleStore>.Success(database.Value.CreateStore(SampleTable.Notes));

        #endregion
    }
}
