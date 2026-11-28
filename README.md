# Single DB .NET sample

Run the same note workflow on Turso, SQLite, LiteDB, or DuckDB. The console app selects one database per run and stores each provider's data in a separate local file.

## Run the sample

Install the .NET 10 SDK and run these commands from the repository root.

```sh
dotnet build
dotnet run --project src/SingleDbDotnetSample -- turso
dotnet run --project src/SingleDbDotnetSample -- sqlite
dotnet run --project src/SingleDbDotnetSample -- litedb
dotnet run --project src/SingleDbDotnetSample -- duckdb
```

Each run inserts or updates note ID 1, then prints the notes ordered by ID. Running the same provider again keeps a single sample note. An omitted or unsupported provider prints usage and exits with code 2.

| Argument | Provider | Database file |
| --- | --- | --- |
| `turso` | [Turso .NET binding](https://github.com/tursodatabase/turso/tree/main/bindings/dotnet) via `Turso.Data.Sqlite.Provider` | `data/notes.turso.db` |
| `sqlite` | `Microsoft.Data.Sqlite` | `data/notes.sqlite.db` |
| `litedb` | `LiteDB` | `data/notes.litedb` |
| `duckdb` | `DuckDB.NET.Data.Full` | `data/notes.duckdb` |

Turso runs in embedded mode without credentials. The path for each file is relative to the working directory.

## Manage notes

Set the provider to `turso`, `sqlite`, `litedb`, or `duckdb`. Use a positive integer ID and quote text containing spaces.

```sh
dotnet run --project src/SingleDbDotnetSample -- sqlite create 42 "First draft"
dotnet run --project src/SingleDbDotnetSample -- sqlite get 42
dotnet run --project src/SingleDbDotnetSample -- sqlite list
dotnet run --project src/SingleDbDotnetSample -- sqlite update 42 "Revised draft"
dotnet run --project src/SingleDbDotnetSample -- sqlite delete 42
```

`create` leaves an existing note intact and reports a conflict. `get`, `update`, and `delete` report a missing note when the ID does not exist. These outcomes exit with code 1. Invalid arguments exit with code 2. The provider-only command still runs the original demo.

## How the Strategy Pattern is used

`NoteSampleWorkflow` validates the provider argument through `SelectNoteStore` and passes the resulting `INoteStore` to `SaveSampleNote`. Each strategy implements the same save-and-list operation. Turso, SQLite, and DuckDB share the parameterized SQL in `SqlNoteStore` and provide their own connections. LiteDB implements the operation through its document collection API.

```mermaid
flowchart TD
    CLI["Run the sample"] --> Select["Select the database strategy"]
    Select -->|Invalid input| Usage["Print usage and exit"]
    Select -->|Supported provider| Save["Save and read the sample note"]
    Save -->|Sample note found| Output["Print the ordered notes"]
    Save -->|Sample note missing| Error["Report verification failure"]
```

```mermaid
flowchart TD
    Workflow["NoteSampleWorkflow"] --> Select["SelectNoteStore"]
    Workflow --> Task["SaveSampleNote"]
    Select --> Store["INoteStore"]
    Task --> Store
    Store --> Sql["SqlNoteStore"]
    Sql --> Turso["TursoNoteStore"]
    Sql --> Sqlite["SqliteNoteStore"]
    Sql --> DuckDb["DuckDbNoteStore"]
    Store --> LiteDb["LiteDbNoteStore"]
```

## Use the context from C#

Reference `SingleDbDotnetSample.csproj` and import `SingleDbDotnetSample.Storage`. Choose one provider when creating the context.

```csharp
using SingleDbDotnetSample.Storage;

var opened = NotesDbContext.Open("sqlite", "data");
if (opened.IsFailure)
{
    Console.Error.WriteLine(opened.Error.Message);
    return;
}

var db = opened.Value;
var created = db.Notes.Add(new Note(42, "First draft"));
var note = db.Notes.Find(42);
```

`NotesDbContext.Notes` has an EF Core-style context and collection API backed by `INoteSet`. Each write persists immediately. `Add` returns false on a duplicate ID, `Update` and `Remove` return false on a missing ID, and `Find` returns null on a missing ID. Use positive integer IDs. The context uses the sample's storage strategies directly. It has no EF Core dependency, change tracker, or `SaveChanges` method. A caller can also construct the context around its own `INoteSet` implementation.
