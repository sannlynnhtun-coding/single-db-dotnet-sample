namespace SingleDbDotnetSample.Storage;

internal interface INoteStore
{
    IReadOnlyList<Note> SaveAndList(Note note);
}
