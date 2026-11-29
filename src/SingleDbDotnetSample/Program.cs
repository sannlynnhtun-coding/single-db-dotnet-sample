#region Select one provider

var name = args.Length == 0 ? "sqlite" : args[0].ToLowerInvariant();
var path = Path.GetFullPath(Path.Combine("data", $"notebooks-{Guid.NewGuid():N}.db"));
IDbProvider? provider = name switch
{
    "turso" => new TursoProvider(path),
    "sqlite" => new SqliteProvider(path),
    "duckdb" => new DuckDbProvider(path),
    _ => null
};

if (provider is null || args.Length > 1)
{
    Console.Error.WriteLine("Usage: SingleDbDotnetSample [turso|sqlite|duckdb]");

    return 2;
}

Directory.CreateDirectory("data");

#endregion

#region Follow one notebook from creation to deletion

const int notebookId = 1;
const int emptyNotebookId = 2;

var database = new Database(provider);
var notebooks = new NotebookService(database);
var notes = new NoteService(database);
notebooks.Initialize();

notebooks.CreateWithNotes(new Notebook(notebookId, "Ideas"), [(1, "First idea")]);
Console.WriteLine($"Created notebook {notebookId} with its first note.");

notebooks.UpdateWithNotes(new Notebook(notebookId, "Refined ideas"), [(1, "Refined idea")]);
Console.WriteLine($"Updated notebook {notebookId} and note 1.");

var entry = notebooks.GetWithNotes(notebookId);
if (entry is null)
{
    throw new InvalidOperationException($"Notebook {notebookId} was not found after updating it.");
}

Console.WriteLine($"Notebook {entry.Notebook.Id}: {entry.Notebook.Title}");
foreach (var note in entry.Notes)
{
    Console.WriteLine($"  Note {note.Id}: {note.Text}");
}

notebooks.Create(new Notebook(emptyNotebookId, "Reading"));
foreach (var notebook in notebooks.ListWithNoteCounts())
{
    Console.WriteLine($"{notebook.Id}: {notebook.Title} (notes: {notebook.NoteCount})");
}

notebooks.DeleteWithNotes(notebookId);
if (notebooks.Get(notebookId) is not null || notes.List(notebookId).Count != 0)
{
    throw new InvalidOperationException($"Notebook {notebookId} or its notes remained after deletion.");
}

var remainingTitle = notebooks.Get(emptyNotebookId);
if (remainingTitle is null || notes.List(emptyNotebookId).Count != 0)
{
    throw new InvalidOperationException($"Notebook {emptyNotebookId} did not remain empty.");
}

Console.WriteLine($"Deleted notebook {notebookId} and its notes.");
Console.WriteLine($"Notebook {emptyNotebookId} remains empty: {remainingTitle}.");
Console.WriteLine($"Database file: {path}");

return 0;

#endregion
