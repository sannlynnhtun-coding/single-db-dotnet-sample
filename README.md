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

`NotebookService.DeleteWithNotes` deletes a notebook and its notes in one transaction. Regular `Delete` returns false for a notebook that still has notes. Turso and SQLite enforce the relationship with a foreign key. DuckDB uses service-level checks so deleting notes and their notebook can commit together.

NotebookService.UpdateWithNotes updates the notebook title and the text of the supplied notes in one transaction. Every supplied note must already belong to the notebook. Other notes keep their current text.

`NotebookService.GetWithNotes(id)` uses one query to return a notebook and its notes in note ID order. An empty notebook has an empty note list. A missing notebook returns `null`.

`NotebookService.ListWithNotes()` uses one query to return all notebooks in ID order, including empty notebooks. Each note list is ordered by note ID.

`NotebookService.ListWithNoteCounts()` returns each notebook's ID, title, and note count in one query, ordered by notebook ID. Empty notebooks have a count of zero.
