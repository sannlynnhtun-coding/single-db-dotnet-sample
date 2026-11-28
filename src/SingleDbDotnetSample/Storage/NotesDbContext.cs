namespace SingleDbDotnetSample.Storage;

public sealed class NotesDbContext
{
    #region Expose the provider-independent notes set

    public NotesDbContext(INoteSet notes)
    {
        ArgumentNullException.ThrowIfNull(notes);

        Notes = notes;
    }

    public INoteSet Notes { get; }

    #endregion

    public static Result<NotesDbContext> Open(string provider, string directory = "data")
    {
        #region Select the store for this context

        var selection = NoteStoreFactory.Select(provider, directory);
        if (selection.IsFailure)
        {
            return Result<NotesDbContext>.Failure(selection.Error);
        }

        return Result<NotesDbContext>.Success(new NotesDbContext(selection.Value));

        #endregion
    }
}
