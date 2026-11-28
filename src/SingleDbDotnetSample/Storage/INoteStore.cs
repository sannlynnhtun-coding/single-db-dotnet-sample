namespace SingleDbDotnetSample.Storage;

internal interface INoteStore : INoteSet
{
    #region Support the original demo workflow

    IReadOnlyList<Note> SaveAndList(Note note);

    #endregion
}
