namespace SingleDbDotnetSample.Storage;

internal abstract class SqlNoteStore(string path) : INoteStore
{
    protected abstract DbConnection CreateConnection(string connectionString);

    public IReadOnlyList<Note> SaveAndList(Note note)
    {
        #region Open the database and create the notes table

        var settings = new DbConnectionStringBuilder
        {
            ["Data Source"] = path
        };

        using var connection = CreateConnection(settings.ConnectionString);
        connection.Open();

        using var create = connection.CreateCommand();
        create.CommandText = "CREATE TABLE IF NOT EXISTS notes (id INTEGER PRIMARY KEY, text TEXT NOT NULL)";
        create.ExecuteNonQuery();

        #endregion

        #region Save the note with parameters

        using var save = connection.CreateCommand();
        save.CommandText = """
            INSERT INTO notes (id, text) VALUES ($id, $text)
            ON CONFLICT (id) DO UPDATE SET text = excluded.text
            """;
        save.BindParameter("id", note.Id);
        save.BindParameter("text", note.Text);
        save.ExecuteNonQuery();

        #endregion

        #region Read the notes in ID order

        using var query = connection.CreateCommand();
        query.CommandText = "SELECT id, text FROM notes ORDER BY id";

        using var reader = query.ExecuteReader();
        var notes = new List<Note>();
        while (reader.Read())
        {
            notes.Add(new Note(reader.GetInt32(0), reader.GetString(1)));
        }

        return notes;

        #endregion
    }
}
