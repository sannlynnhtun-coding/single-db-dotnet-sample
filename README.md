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

LiteDB uses its [native SQL-like syntax](https://www.litedb.org/api/). Use `SELECT $` to return individual documents and `@name` for query parameters. Use `InsertDocument` to write typed values into any collection.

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
