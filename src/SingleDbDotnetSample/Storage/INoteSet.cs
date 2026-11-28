namespace SingleDbDotnetSample.Storage;

public interface INoteSet
{
    #region Write notes immediately and query persisted notes

    bool Add(Note note);

    Note? Find(int id);

    IReadOnlyList<Note> List();

    bool Update(Note note);

    bool Remove(int id);

    #endregion
}
