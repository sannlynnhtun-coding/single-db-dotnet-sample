namespace SingleDbDotnetSample.Features.Notes.NoteSample.Manage.Tasks;

internal static class ApplyNoteCommand
{
    public static Result<IReadOnlyList<SampleRecord>> Apply(
        SampleDatabase database,
        SampleTable table,
        NoteCommand command)
    {
        #region Run the selected operation

        var store = database.CreateStore(table);

        return command.Action switch
        {
            NoteAction.Create => Add(store, table, new SampleRecord(command.Id, command.Text!)),
            NoteAction.Get => Find(store, table, command.Id),
            NoteAction.List => Result<IReadOnlyList<SampleRecord>>.Success(store.List()),
            NoteAction.ListUnassigned => database.InTransaction(active =>
                Result<IReadOnlyList<SampleRecord>>.Success(new NotebookAssignments(active).ListUnassignedNotes())),
            NoteAction.Update => Update(store, table, new SampleRecord(command.Id, command.Text!)),
            NoteAction.Delete => Remove(database, table, command.Id),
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

    private static Result<IReadOnlyList<SampleRecord>> Remove(SampleDatabase database, SampleTable table, int id)
    {
        #region Keep record deletion and assignment cleanup together

        return database.InTransaction(active =>
        {
            var assignments = new NotebookAssignments(active);
            if (table == SampleTable.Notebooks && assignments.HasNotes(id))
            {
                return Result<IReadOnlyList<SampleRecord>>.Failure(
                    new Error("notebooks.in_use", $"Notebook {id} has notes. Move or delete them first."));
            }

            var store = active.CreateStore(table);
            if (!store.Remove(id))
            {
                return Missing(table, id);
            }

            if (table == SampleTable.Notes)
            {
                assignments.Remove(id);
            }

            return Result<IReadOnlyList<SampleRecord>>.Success([]);
        });

        #endregion
    }

    private static Result<IReadOnlyList<SampleRecord>> Missing(SampleTable table, int id) =>
        Result<IReadOnlyList<SampleRecord>>.Failure(
            new Error($"{table.Name}.missing", $"{table.DisplayName} {id} was not found."));

    #endregion
}
