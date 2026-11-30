namespace SingleDbDotnetSample.Features;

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

    #region Read notebooks and their notes in one query

    private const string SelectWithNotes = """
        SELECT notebooks.id, notebooks.title, notes.id, notes.text
        FROM notebooks
        LEFT JOIN notes ON notes.notebook_id = notebooks.id
        """;

    public NotebookWithNotes? GetWithNotes(int id) =>
        ReadWithNotes(SelectWithNotes + " WHERE notebooks.id = $id ORDER BY notes.id", new
        {
            id
        }).SingleOrDefault();

    public IReadOnlyList<NotebookWithNotes> ListWithNotes() =>
        ReadWithNotes(SelectWithNotes + " ORDER BY notebooks.id, notes.id");

    private IReadOnlyList<NotebookWithNotes> ReadWithNotes(string sql, object? parameters = null)
    {
        var rows = database.Query<(int Id, string Title, int? NoteId, string? Text)>(sql, parameters);

        return rows
            .GroupBy(row => (row.Id, row.Title))
            .Select(group =>
            {
                var notebook = new Notebook(group.Key.Id, group.Key.Title);
                var notes = group
                    .Where(row => row.NoteId.HasValue)
                    .Select(row => new Note(row.NoteId.GetValueOrDefault(), notebook.Id, row.Text!))
                    .ToArray();

                return new NotebookWithNotes(notebook, notes);
            })
            .ToArray();
    }

    #endregion

    #region Count notes for every notebook in one query

    public IReadOnlyList<(int Id, string Title, long NoteCount)> ListWithNoteCounts() =>
        database.Query<(int Id, string Title, long NoteCount)>("""
            SELECT notebooks.id, notebooks.title, COUNT(notes.id)
            FROM notebooks
            LEFT JOIN notes ON notes.notebook_id = notebooks.id
            GROUP BY notebooks.id, notebooks.title
            ORDER BY notebooks.id
            """);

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
