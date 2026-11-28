namespace SingleDbDotnetSample.Features.Notes.NoteSample.Manage.Tasks;

internal static class ApplyNoteCommand
{
    public static Result<IReadOnlyList<SampleRecord>> Apply(
        ISampleStore store,
        SampleTable table,
        NoteCommand command)
    {
        #region Run the selected operation

        return command.Action switch
        {
            NoteAction.Create => Add(store, table, new SampleRecord(command.Id, command.Text!)),
            NoteAction.Get => Find(store, table, command.Id),
            NoteAction.List => Result<IReadOnlyList<SampleRecord>>.Success(store.List()),
            NoteAction.Update => Update(store, table, new SampleRecord(command.Id, command.Text!)),
            NoteAction.Delete => Remove(store, table, command.Id),
            _ => throw new ArgumentOutOfRangeException(nameof(command))
        };

        #endregion
    }

    #region Convert store outcomes to command results

    private static Result<IReadOnlyList<SampleRecord>> Add(
        ISampleStore store,
        SampleTable table,
        SampleRecord record) =>
        store.Add(record)
            ? Result<IReadOnlyList<SampleRecord>>.Success([record])
            : Result<IReadOnlyList<SampleRecord>>.Failure(
                new Error($"{table.Name}.conflict", $"{table.DisplayName} {record.Id} already exists."));

    private static Result<IReadOnlyList<SampleRecord>> Find(ISampleStore store, SampleTable table, int id)
    {
        var record = store.Find(id);

        return record is null ? Missing(table, id) : Result<IReadOnlyList<SampleRecord>>.Success([record]);
    }

    private static Result<IReadOnlyList<SampleRecord>> Update(
        ISampleStore store,
        SampleTable table,
        SampleRecord record) =>
        store.Update(record) ? Result<IReadOnlyList<SampleRecord>>.Success([record]) : Missing(table, record.Id);

    private static Result<IReadOnlyList<SampleRecord>> Remove(ISampleStore store, SampleTable table, int id) =>
        store.Remove(id) ? Result<IReadOnlyList<SampleRecord>>.Success([]) : Missing(table, id);

    private static Result<IReadOnlyList<SampleRecord>> Missing(SampleTable table, int id) =>
        Result<IReadOnlyList<SampleRecord>>.Failure(
            new Error($"{table.Name}.missing", $"{table.DisplayName} {id} was not found."));

    #endregion
}
