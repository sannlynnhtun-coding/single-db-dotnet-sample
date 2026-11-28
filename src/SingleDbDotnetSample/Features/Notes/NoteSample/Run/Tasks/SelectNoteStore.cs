namespace SingleDbDotnetSample.Features.Notes.NoteSample.Run.Tasks;

internal static class SelectNoteStore
{
    public static Result<INoteStore> Select(string[] args)
    {
        #region Validate the provider argument

        if (args.Length != 1)
        {
            return Result<INoteStore>.Failure(new Error("provider.usage", "Supply exactly one database provider."));
        }

        return NoteStoreFactory.Select(args[0], "data");

        #endregion
    }
}
