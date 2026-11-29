# Single DB .NET sample

A small notebook CRUD example with Dapper and three interchangeable database providers. Requires the .NET 10 SDK.

```sh
dotnet run --project src/SingleDbDotnetSample -- sqlite
```

Use `turso`, `sqlite`, or `duckdb`. SQLite is the default. Each run creates a new database under `data/`.

- `IDbProvider` creates a connection for the selected database.
- `Database` runs shared Dapper queries, writes, and transactions.
- `NotebookService` contains notebook CRUD. `CreateMany` inserts a batch in one transaction.
- `Program.cs` selects the provider and calls the service.

The demo creates a notebook, updates and reads it, inserts two more in a transaction, deletes the original, and prints the remaining notebooks.

NoteService manages notes inside a notebook. A note must reference an existing notebook. Delete its notes before deleting the notebook.

NotebookService.CreateWithNotes creates a notebook and its notes in one transaction. If a note insert fails, the entire operation rolls back.
