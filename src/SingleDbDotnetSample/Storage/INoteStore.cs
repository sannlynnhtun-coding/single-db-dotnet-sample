namespace SingleDbDotnetSample.Storage;

internal interface INoteStore
{
    #region Write notes immediately and query persisted notes

    bool Add(Note note);

    Note? Find(int id);

    IReadOnlyList<Note> List();

    bool Update(Note note);

    bool Remove(int id);

    #endregion

    #region Support the original demo workflow

    IReadOnlyList<Note> SaveAndList(Note note);

    #endregion
}
