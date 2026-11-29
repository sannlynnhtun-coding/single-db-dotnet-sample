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

#region Call the notebook service

var database = new Database(provider);
var notebooks = new NotebookService(database);
notebooks.Initialize();

notebooks.Create(new Notebook(1, "Projects"));
notebooks.Update(new Notebook(1, "Work projects"));
Console.WriteLine($"Updated notebook: {notebooks.Get(1)}");

notebooks.CreateMany([new Notebook(3, "Reading"), new Notebook(4, "Archive")]);
notebooks.Delete(1);

foreach (var notebook in notebooks.List())
{
    Console.WriteLine($"{notebook.Id}: {notebook.Title}");
}

#endregion

#region Create a notebook with notes, then manage its notes

var notes = new NoteService(database);

notebooks.CreateWithNotes(new Notebook(2, "Ideas"), [(1, "First idea")]);
notebooks.UpdateWithNotes(new Notebook(2, "Refined ideas"), [(1, "Refined idea")]);
notes.Create(new Note(2, 2, "Temporary note"));
notes.Delete(2, 2);

var reading = notebooks.GetWithNotes(3);
if (reading is not null)
{
    Console.WriteLine($"{reading.Notebook.Title}: {reading.Notes.Count} notes");
}

var ideas = notebooks.GetWithNotes(2);
if (ideas is not null)
{
    Console.WriteLine($"{ideas.Notebook.Title}: {ideas.Notes.Count} note(s)");
    foreach (var note in ideas.Notes)
    {
        Console.WriteLine($"Notebook {ideas.Notebook.Id}, note {note.Id}: {note.Text}");
    }
}

notebooks.DeleteWithNotes(2);
Console.WriteLine("Deleted notebook 2 and its notes.");

Console.WriteLine($"Database file: {path}");

return 0;

#endregion
