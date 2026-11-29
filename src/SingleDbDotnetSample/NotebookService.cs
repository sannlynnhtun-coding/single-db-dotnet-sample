namespace SingleDbDotnetSample;

internal sealed class NotebookService(Database database)
{
    private const string Insert = "INSERT INTO notebooks (id, title) VALUES ($Id, $Title)";

    private const string UpdateNotebook = "UPDATE notebooks SET title = $Title WHERE id = $Id";

    private const string DeleteNotebook = "DELETE FROM notebooks WHERE id = $id";

    #region Create the table and manage notebooks

    public void Initialize()
    {
        database.Execute("CREATE TABLE IF NOT EXISTS notebooks (id INTEGER PRIMARY KEY, title TEXT NOT NULL)");

        new NoteService(database).Initialize();
    }

    public void Create(Notebook notebook) =>
        database.Execute(Insert, notebook);

    public string? Get(int id) =>
        database.Query<string>("SELECT title FROM notebooks WHERE id = $id", new
        {
            id
        }).SingleOrDefault();

    public IReadOnlyList<(int Id, string Title)> List() =>
        database.Query<(int Id, string Title)>("SELECT id, title FROM notebooks ORDER BY id");

    public bool Update(Notebook notebook) =>
        database.Execute(UpdateNotebook, notebook) > 0;

    public bool Delete(int id) =>
        database.Execute("""
            DELETE FROM notebooks
            WHERE id = $id AND NOT EXISTS (SELECT 1 FROM notes WHERE notebook_id = $id)
            """, new
        {
            id
        }) > 0;

    #endregion

    #region Read a notebook and its notes in one query

    public NotebookWithNotes? GetWithNotes(int id)
    {
        var rows = database.Query<(int Id, string Title, int? NoteId, string? Text)>("""
            SELECT notebooks.id, notebooks.title, notes.id, notes.text
            FROM notebooks
            LEFT JOIN notes ON notes.notebook_id = notebooks.id
            WHERE notebooks.id = $id
            ORDER BY notes.id
            """, new
        {
            id
        });

        if (rows.Count == 0)
        {
            return null;
        }

        var first = rows[0];
        var notes = new List<Note>();
        foreach (var row in rows)
        {
            if (row.NoteId is int noteId)
            {
                notes.Add(new Note(noteId, first.Id, row.Text!));
            }
        }

        return new NotebookWithNotes(new Notebook(first.Id, first.Title), notes);
    }

    #endregion

    #region Create a notebook and its notes in a single transaction

    public void CreateWithNotes(Notebook notebook, IEnumerable<(int Id, string Text)> notes) =>
        database.InTransaction((connection, transaction) =>
        {
            connection.Execute(Insert, notebook, transaction);

            foreach (var note in notes)
            {
                connection.Execute(NoteService.Insert, new Note(note.Id, notebook.Id, note.Text), transaction);
            }
        });

    #endregion

    #region Update a notebook and its notes in a single transaction

    public void UpdateWithNotes(Notebook notebook, IEnumerable<(int Id, string Text)> notes) =>
        database.InTransaction((connection, transaction) =>
        {
            var updated = connection.Execute(UpdateNotebook, notebook, transaction);
            if (updated == 0)
            {
                throw new InvalidOperationException($"Notebook {notebook.Id} does not exist.");
            }

            foreach (var note in notes)
            {
                var updatedNote = connection.Execute(
                    NoteService.UpdateNote,
                    new Note(note.Id, notebook.Id, note.Text),
                    transaction);
                if (updatedNote == 0)
                {
                    throw new InvalidOperationException($"Note {note.Id} does not belong to notebook {notebook.Id}.");
                }
            }
        });

    #endregion

    #region Delete a notebook and its notes in a single transaction

    public void DeleteWithNotes(int id) =>
        database.InTransaction((connection, transaction) =>
        {
            var parameters = new
            {
                id
            };

            connection.Execute("DELETE FROM notes WHERE notebook_id = $id", parameters, transaction);
            connection.Execute(DeleteNotebook, parameters, transaction);
        });

    #endregion

    #region Create multiple notebooks in a single transaction

    public void CreateMany(IEnumerable<Notebook> notebooks) =>
        database.InTransaction((connection, transaction) =>
        {
            foreach (var notebook in notebooks)
            {
                connection.Execute(Insert, notebook, transaction);
            }
        });

    #endregion
}

internal sealed record Notebook(int Id, string Title);

internal sealed record NotebookWithNotes(Notebook Notebook, IReadOnlyList<Note> Notes);
