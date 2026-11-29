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

var notebooks = new NotebookService(new Database(provider));
notebooks.Initialize();

notebooks.Create(new Notebook(1, "Projects"));
notebooks.Update(new Notebook(1, "Work projects"));
Console.WriteLine($"Updated notebook: {notebooks.Get(1)}");

notebooks.CreateMany([new Notebook(2, "Ideas"), new Notebook(3, "Reading")]);
notebooks.Delete(1);

foreach (var notebook in notebooks.List())
{
    Console.WriteLine($"{notebook.Id}: {notebook.Title}");
}

Console.WriteLine($"Database file: {path}");

return 0;

#endregion
