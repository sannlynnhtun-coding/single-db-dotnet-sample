namespace SingleDbDotnetSample.Storage;

internal interface INoteStore
{
    #region Persist and query notes

    bool Add(Note note);

    Note? Find(int id);

    IReadOnlyList<Note> List();

    bool Update(Note note);

    bool Remove(int id);

    IReadOnlyList<Note> SaveAndList(Note note);

    #endregion
}
