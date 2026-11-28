namespace SingleDbDotnetSample.Storage;

internal sealed class SqlNoteStore(DatabaseClient database) : INoteStore
{
    #region Read and write notes

    public bool Add(Note note)
    {
        EnsureTable();

        return database.Execute(
            "INSERT INTO notes (id, text) VALUES ($Id, $Text) ON CONFLICT (id) DO NOTHING",
            note) > 0;
    }

    public Note? Find(int id)
    {
        EnsureTable();

        return database.Query<(int Id, string Text)>("SELECT id, text FROM notes WHERE id = $id", new
            {
                id
            })
            .Select(row => new Note(row.Id, row.Text))
            .SingleOrDefault();
    }

    public IReadOnlyList<Note> List()
    {
        EnsureTable();

        return database.Query<(int Id, string Text)>("SELECT id, text FROM notes ORDER BY id")
            .Select(row => new Note(row.Id, row.Text))
            .ToArray();
    }

    public bool Update(Note note)
    {
        EnsureTable();

        return database.Execute("UPDATE notes SET text = $Text WHERE id = $Id", note) > 0;
    }

    public bool Remove(int id)
    {
        EnsureTable();

        return database.Execute("DELETE FROM notes WHERE id = $id", new
        {
            id
        }) > 0;
    }

    public IReadOnlyList<Note> SaveAndList(Note note)
    {
        EnsureTable();

        database.Execute("""
            INSERT INTO notes (id, text) VALUES ($Id, $Text)
            ON CONFLICT (id) DO UPDATE SET text = excluded.text
            """, note);

        return List();
    }

    private void EnsureTable() =>
        database.Execute("CREATE TABLE IF NOT EXISTS notes (id INTEGER PRIMARY KEY, text TEXT NOT NULL)");

    #endregion
}
