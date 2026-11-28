namespace SingleDbDotnetSample.Features.Notes.NoteSample.Manage.Tasks;

internal static class ApplyNoteCommand
{
    public static Result<IReadOnlyList<Note>> Apply(INoteStore store, NoteCommand command)
    {
        #region Run the selected database operation

        Directory.CreateDirectory("data");

        return command.Action switch
        {
            NoteAction.Create => Add(store, new Note(command.Id, command.Text!)),
            NoteAction.Get => Find(store, command.Id),
            NoteAction.List => Result<IReadOnlyList<Note>>.Success(store.List()),
            NoteAction.Update => Update(store, new Note(command.Id, command.Text!)),
            NoteAction.Delete => Remove(store, command.Id),
            _ => throw new ArgumentOutOfRangeException(nameof(command))
        };

        #endregion
    }

    #region Convert store outcomes to note results

    private static Result<IReadOnlyList<Note>> Add(INoteStore store, Note note) =>
        store.Add(note)
            ? Result<IReadOnlyList<Note>>.Success([note])
            : Result<IReadOnlyList<Note>>.Failure(new Error("notes.conflict", $"Note {note.Id} already exists."));

    private static Result<IReadOnlyList<Note>> Find(INoteStore store, int id)
    {
        var note = store.Find(id);

        return note is null ? Missing(id) : Result<IReadOnlyList<Note>>.Success([note]);
    }

    private static Result<IReadOnlyList<Note>> Update(INoteStore store, Note note) =>
        store.Update(note) ? Result<IReadOnlyList<Note>>.Success([note]) : Missing(note.Id);

    private static Result<IReadOnlyList<Note>> Remove(INoteStore store, int id) =>
        store.Remove(id) ? Result<IReadOnlyList<Note>>.Success([]) : Missing(id);

    private static Result<IReadOnlyList<Note>> Missing(int id) =>
        Result<IReadOnlyList<Note>>.Failure(new Error("notes.missing", $"Note {id} was not found."));

    #endregion
}
