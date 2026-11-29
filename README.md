# Single DB .NET sample

Manage notes and notebooks on Turso, SQLite, LiteDB, or DuckDB. The console app selects one database per run and stores each provider's data in a separate local file.

## Minimal SQL notebook sample

[NotebookSample](samples/NotebookSample/Program.cs) shows how to switch between three `IDbProvider` implementations and call notebook CRUD from one service. The `Database` class owns the shared Dapper commands and the transaction used by `CreateMany`.

```sh
dotnet run --project samples/NotebookSample -- sqlite
```

Pass `turso` or `duckdb` to switch engines. Each run creates a new database under `data/`.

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

## List notes with notebook titles

```sh
dotnet run --project src/SingleDbDotnetSample -- sqlite list-with-notebooks
```

Every note appears once, ordered by note ID. Assigned notes show the current notebook title, such as `7: First draft (notebook: Projects)`. Standalone and previously unassigned notes show `(unassigned)`. The existing `list` and `list-unassigned` commands keep their usual output.

## List unassigned notes

Use `list-unassigned` to show notes that do not belong to any notebook, ordered by note ID.

```sh
dotnet run --project src/SingleDbDotnetSample -- sqlite list-unassigned
```

The result includes standalone notes and notes removed from a notebook with `unassign`. The regular `list` command shows all notes. If every note belongs to a notebook or the database is empty, `list-unassigned` prints `No unassigned notes.` and exits successfully.

## Manage notebooks

The `notebooks` table or LiteDB collection stores an integer ID and a title. It lives in the same provider file as `notes`, and each has its own IDs.

```sh
dotnet run --project src/SingleDbDotnetSample -- sqlite notebooks create 42 "Project ideas"
dotnet run --project src/SingleDbDotnetSample -- sqlite notebooks get 42
dotnet run --project src/SingleDbDotnetSample -- sqlite notebooks list
dotnet run --project src/SingleDbDotnetSample -- sqlite notebooks update 42 "Project drafts"
dotnet run --project src/SingleDbDotnetSample -- sqlite notebooks delete 42
```

Use any of the four provider names. Notebooks use the same exit codes as notes.

## List notebooks with note counts

```sh
dotnet run --project src/SingleDbDotnetSample -- sqlite notebooks list-counts
```

Each line shows the notebook ID, title, and count of currently assigned notes, ordered by notebook ID. Empty notebooks show `(notes: 0)`, and an empty database prints `No notebooks.` Unassigned notes are excluded from the counts. The existing `notebooks list` command still prints only notebook IDs and titles.

## Create a note in a notebook

After creating a notebook, use its ID followed by a new note ID and the quoted note text.

```sh
dotnet run --project src/SingleDbDotnetSample -- sqlite notebooks create-note 42 7 "Investigate query performance"
dotnet run --project src/SingleDbDotnetSample -- sqlite notebooks notes 42
```

`create-note` creates the note and its link in one `DatabaseClient` transaction. The notebook must exist, and the note ID must be unused across the database. A missing notebook or duplicate note ID returns exit code 1 without changing an existing note or assignment.

## Assign and list notebook notes

Existing notes are unassigned until you attach them to a notebook. Create the notebook and note with the existing commands, then run:

```sh
dotnet run --project src/SingleDbDotnetSample -- sqlite notebooks assign 42 7
dotnet run --project src/SingleDbDotnetSample -- sqlite notebooks notes 42
dotnet run --project src/SingleDbDotnetSample -- sqlite notebooks unassign 42 7
```

The IDs in `assign` and `unassign` are the notebook ID followed by the note ID. Assigning the note again moves it to the selected notebook. Listing returns notes in ID order and reports a missing notebook separately from an empty notebook. Unassigning removes the specified link and keeps the note available through the regular note commands. A missing link returns exit code 1. Deleting a note also removes its assignment. Empty the notebook by moving, unassigning, or deleting its notes before deleting it.

Each note has an optional notebook ID. The CLI checks both records before changing an assignment and uses a transaction for relationship changes.

```mermaid
flowchart LR
    User["CLI user"] --> Assign["Assign, move, or unassign a note"]
    User --> List["List notes in a notebook"]
```

```mermaid
flowchart TD
    Input["Notebook command"] --> Validate["Validate command and IDs"]
    Validate -->|Invalid| Usage["Print usage and exit"]
    Validate -->|Valid| Parent["Find the notebook"]
    Parent -->|Missing| Failure["Report the missing record"]
    Parent -->|Found| Action{"Command"}
    Action -->|Notes| Read["Read and display assigned notes"]
    Action -->|Assign or unassign| Child["Find the note"]
    Child -->|Missing| Failure
    Child -->|Found| Save["Apply the change and report its outcome"]
```

### Existing databases

Before writing directly to an existing sample database with `DatabaseClient`, upgrade it once. For the default sample file, run the command from the same working directory you used to create the database.

```sh
dotnet run --project src/SingleDbDotnetSample -- sqlite upgrade
```

For a custom database path or a caller that writes from C#, use the client returned by the upgrade.

```csharp
using SingleDbDotnetSample.Storage;

var db = NotebookDatabaseUpgrade.Upgrade(DatabaseProvider.Sqlite, "data/notes.sqlite.db");
db.Execute("DELETE FROM notes WHERE id = $id", new { id = 7 });
```

Both entry points can be rerun safely. The upgrade keeps links only when both the note and notebook exist, then retires the old links. Once upgraded, directly deleting a note also removes its assignment. If a note ID was already reused through direct writes on the legacy schema, the old link contains only the ID and cannot distinguish the original note from its replacement.

## Move a note between notebooks

Use the source notebook ID, the destination notebook ID, and the note ID in that order.

```sh
dotnet run --project src/SingleDbDotnetSample -- sqlite notebooks move 42 84 7
dotnet run --project src/SingleDbDotnetSample -- sqlite notebooks notes 84
```

Both notebooks must exist and have different IDs. The note must currently belong to the source notebook. The command updates only the assignment in a `DatabaseClient` transaction. Missing records or a mismatched source return exit code 1 and leave the assignment as it was. Invalid arguments return exit code 2.

## CLI workflow

```mermaid
flowchart TD
    Input["CLI arguments"] --> Route["Choose the command"]
    Route --> Validate["Select provider and validate arguments"]
    Validate -->|Invalid| Usage["Report usage and exit 2"]
    Validate -->|Valid| Work["Run the command's storage operation"]
    Work -->|Expected failure| Failed["Report the reason and exit 1"]
    Work -->|Success| Output["Print the result and exit 0"]
```

## Storage workflow

```mermaid
flowchart TD
    Task["Command task"] --> Sample["SampleDatabase"]
    Sample -->|Simple CRUD| Store["Sample store"]
    Sample -->|Upgrade or transactional operation| Transaction["Open transaction and ensure notebook schema"]
    Transaction --> Action["Run operation and commit on success"]
    Store --> Client["DatabaseClient"]
    Action --> Client
    Client --> Sql["Shared Dapper commands"]
    Sql --> Turso["Turso connection"]
    Sql --> Sqlite["SQLite connection"]
    Sql --> DuckDb["DuckDB connection"]
    Client --> Lite["LiteDB commands"]
```

Each CLI workflow owns its output and exit codes. Tasks apply the operation's rules and return a result. Provider selection happens in `DatabaseClient`, and the three SQL providers share query, execution, and transaction handling.


## Use the generic database client

Reference `SingleDbDotnetSample.csproj` and import `SingleDbDotnetSample.Storage`. Pass a provider, a database file path, and native commands to `DatabaseClient`. The client contains no table or collection mappings.

### Turso, SQLite, and DuckDB

The SQL strategy calls [Dapper](https://github.com/DapperLib/Dapper). This example works with `DatabaseProvider.Turso`, `DatabaseProvider.Sqlite`, and `DatabaseProvider.DuckDb`. Use a separate file for each engine.

```csharp
using SingleDbDotnetSample.Storage;

var db = new DatabaseClient(DatabaseProvider.Sqlite, "data/inventory.sqlite.db");

db.Execute("CREATE TABLE IF NOT EXISTS inventory (id INTEGER PRIMARY KEY, name VARCHAR NOT NULL)");
db.Execute("CREATE TABLE IF NOT EXISTS audit_events (message VARCHAR NOT NULL)");

var values = new
{
    id = 7,
    name = "Notebook"
};

db.Execute("INSERT INTO inventory (id, name) VALUES ($id, $name)", values);

var audit = new
{
    message = "Inventory item added"
};

db.Execute("INSERT INTO audit_events (message) VALUES ($message)", audit);

var items = db.Query<InventoryRow>("SELECT id, name FROM inventory WHERE id = $id", values);
var messages = db.Query<string>("SELECT message FROM audit_events");

public sealed class InventoryRow
{
    public int Id { get; set; }

    public string Name { get; set; } = "";
}
```

### LiteDB

LiteDB uses its [native SQL-like syntax](https://www.litedb.org/api/). Use `SELECT $` to return individual documents and `@name` for query parameters. Parameters can be supplied through an object, a string-keyed dictionary, or a BSON document. Missing parameters throw before the command runs. An explicit null remains a bound value. Use `InsertDocument` to write typed values into any collection.

```csharp
using SingleDbDotnetSample.Storage;

var db = new DatabaseClient(DatabaseProvider.LiteDb, "data/inventory.litedb");
db.InsertDocument("inventory", new InventoryRow
{
    Id = 7,
    Name = "Notebook"
});

var values = new
{
    id = 7,
    name = "Hardcover notebook"
};

db.Execute("UPDATE inventory SET Name = @name WHERE _id = @id", values);
var items = db.Query<InventoryRow>("SELECT $ FROM inventory WHERE _id = @id", values);
db.Execute("DELETE inventory WHERE _id = @id", values);

public sealed class InventoryRow
{
    public int Id { get; set; }

    public string Name { get; set; } = "";
}
```

`Query<T>` buffers results before closing the database. `Execute` uses the engine's affected-record count when available. Each call opens its own database connection. Commands use the selected engine's syntax, including its rules for schema creation and parameters. Use parameters for values and keep identifiers such as table names in application-controlled command text.

## Run the regression tests

```sh
dotnet test -c Release
```

The tests use temporary database files. They cover LiteDB parameter binding and note deletion, ID reuse, and legacy assignment migration on all four providers.
