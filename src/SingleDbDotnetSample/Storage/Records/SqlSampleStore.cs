namespace SingleDbDotnetSample.Storage.Records;

internal sealed class SqlSampleStore(DatabaseClient database, SampleTable table) : ISampleStore
{
    #region Read and write sample records

    public bool Add(SampleRecord note)
    {
        EnsureTable();

        return database.Execute(
            $"INSERT INTO {table.Name} (id, {table.ValueColumn}) VALUES ($Id, $Text) ON CONFLICT (id) DO NOTHING",
            note) > 0;
    }

    public SampleRecord? Find(int id)
    {
        EnsureTable();

        return database.Query<(int Id, string Text)>($"SELECT id, {table.ValueColumn} FROM {table.Name} WHERE id = $id", new
            {
                id
            })
            .Select(row => new SampleRecord(row.Id, row.Text))
            .SingleOrDefault();
    }

    public IReadOnlyList<SampleRecord> List()
    {
        EnsureTable();

        return database.Query<(int Id, string Text)>($"SELECT id, {table.ValueColumn} FROM {table.Name} ORDER BY id")
            .Select(row => new SampleRecord(row.Id, row.Text))
            .ToArray();
    }

    public bool Update(SampleRecord note)
    {
        EnsureTable();

        return database.Execute($"UPDATE {table.Name} SET {table.ValueColumn} = $Text WHERE id = $Id", note) > 0;
    }

    public bool Remove(int id)
    {
        EnsureTable();

        return database.Execute($"DELETE FROM {table.Name} WHERE id = $id", new
        {
            id
        }) > 0;
    }

    public IReadOnlyList<SampleRecord> SaveAndList(SampleRecord note)
    {
        EnsureTable();

        database.Execute($"""
            INSERT INTO {table.Name} (id, {table.ValueColumn}) VALUES ($Id, $Text)
            ON CONFLICT (id) DO UPDATE SET {table.ValueColumn} = excluded.{table.ValueColumn}
            """, note);

        return List();
    }

    internal void EnsureTable()
    {
        var assignmentColumn = table == SampleTable.Notes ? ", notebook_id INTEGER" : "";

        database.Execute(
            $"CREATE TABLE IF NOT EXISTS {table.Name} (id INTEGER PRIMARY KEY, {table.ValueColumn} TEXT NOT NULL{assignmentColumn})");
    }

    #endregion
}
