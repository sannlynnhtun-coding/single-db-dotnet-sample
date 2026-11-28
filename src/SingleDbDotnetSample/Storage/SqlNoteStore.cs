namespace SingleDbDotnetSample.Storage;

internal abstract class SqlNoteStore(string path) : INoteStore
{
    protected abstract DbConnection CreateConnection(string connectionString);

    #region Read and write notes

    public bool Add(Note note) =>
        Write("INSERT INTO notes (id, text) VALUES ($id, $text) ON CONFLICT (id) DO NOTHING", note.Id, note.Text);

    public Note? Find(int id) => Read("SELECT id, text FROM notes WHERE id = $id", id).SingleOrDefault();

    public IReadOnlyList<Note> List() => Read("SELECT id, text FROM notes ORDER BY id");

    public bool Update(Note note) =>
        Write("UPDATE notes SET text = $text WHERE id = $id", note.Id, note.Text);

    public bool Remove(int id) => Write("DELETE FROM notes WHERE id = $id", id);

    public IReadOnlyList<Note> SaveAndList(Note note)
    {
        #region Upsert the demo note and read the notes

        Write("""
            INSERT INTO notes (id, text) VALUES ($id, $text)
            ON CONFLICT (id) DO UPDATE SET text = excluded.text
            """, note.Id, note.Text);

        return List();

        #endregion
    }

    #endregion

    private bool Write(string sql, int id, string? text = null)
    {
        #region Bind the values and execute the write

        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        command.BindParameter("id", id);
        if (text is not null)
        {
            command.BindParameter("text", text);
        }

        return command.ExecuteNonQuery() > 0;

        #endregion
    }

    private IReadOnlyList<Note> Read(string sql, int? id = null)
    {
        #region Bind the optional ID and read the results

        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        if (id is int noteId)
        {
            command.BindParameter("id", noteId);
        }

        using var reader = command.ExecuteReader();
        var notes = new List<Note>();
        while (reader.Read())
        {
            notes.Add(new Note(reader.GetInt32(0), reader.GetString(1)));
        }

        return notes;

        #endregion
    }

    private DbConnection Open()
    {
        #region Open the connection and ensure the schema exists

        path.EnsureDatabaseDirectory();
        var settings = new DbConnectionStringBuilder
        {
            ["Data Source"] = path
        };

        var connection = CreateConnection(settings.ConnectionString);
        try
        {
            connection.Open();

            using var create = connection.CreateCommand();
            create.CommandText = "CREATE TABLE IF NOT EXISTS notes (id INTEGER PRIMARY KEY, text TEXT NOT NULL)";
            create.ExecuteNonQuery();

            return connection;
        }
        catch
        {
            connection.Dispose();
            throw;
        }

        #endregion
    }
}
