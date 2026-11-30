namespace SingleDbDotnetSample.Features;

internal sealed class NoteService(Database database)
{
    internal const string Insert = "INSERT INTO notes (id, notebook_id, text) VALUES ($Id, $NotebookId, $Text)";

    internal const string UpdateNote = "UPDATE notes SET text = $Text WHERE notebook_id = $NotebookId AND id = $Id";

    #region Create the table and manage notes within a notebook

    public void Initialize()
    {
        #region Apply the foreign key where child and parent can be deleted together

        var foreignKey = database.SupportsNotebookForeignKey ? " REFERENCES notebooks(id)" : "";

        database.Execute($"""
            CREATE TABLE IF NOT EXISTS notes (
                id INTEGER PRIMARY KEY,
                notebook_id INTEGER NOT NULL{foreignKey},
                text TEXT NOT NULL
            )
            """);

        #endregion
    }

    public void Create(Note note)
    {
        #region Insert only when the notebook exists

        var inserted = database.Execute("""
            INSERT INTO notes (id, notebook_id, text)
            SELECT $Id, $NotebookId, $Text FROM notebooks WHERE id = $NotebookId
            """, note);

        if (inserted == 0)
        {
            throw new InvalidOperationException($"Notebook {note.NotebookId} does not exist.");
        }

        #endregion
    }

    public string? Get(int notebookId, int id) =>
        database.Query<string>("SELECT text FROM notes WHERE notebook_id = $notebookId AND id = $id", new
        {
            notebookId,
            id
        }).SingleOrDefault();

    public IReadOnlyList<(int Id, string Text)> List(int notebookId) =>
        database.Query<(int Id, string Text)>("SELECT id, text FROM notes WHERE notebook_id = $notebookId ORDER BY id", new
        {
            notebookId
        });

    public bool Update(Note note) =>
        database.Execute(UpdateNote, note) > 0;

    public bool Delete(int notebookId, int id) =>
        database.Execute("DELETE FROM notes WHERE notebook_id = $notebookId AND id = $id", new
        {
            notebookId,
            id
        }) > 0;

    #endregion
}

internal sealed record Note(int Id, int NotebookId, string Text);
