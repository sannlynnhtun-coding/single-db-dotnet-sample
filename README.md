# Single DB .NET sample

[![Notebook regression tests on main](https://github.com/sannlynnhtun-coding/single-db-dotnet-sample/actions/workflows/regression.yml/badge.svg?branch=main&event=push)](https://github.com/sannlynnhtun-coding/single-db-dotnet-sample/actions/workflows/regression.yml?query=branch%3Amain)

A small notebook and notes example with Dapper and three interchangeable database providers. Requires the .NET 10 SDK.

## Run the walkthrough

From the repository root, build once, then run the command for your provider.

```sh
dotnet build SingleDbDotnetSample.slnx -c Release

dotnet run --project src/SingleDbDotnetSample -c Release --no-build -- turso
dotnet run --project src/SingleDbDotnetSample -c Release --no-build -- sqlite
dotnet run --project src/SingleDbDotnetSample -c Release --no-build -- duckdb
```

SQLite is the default. Each run creates a fresh database file under `data/` in the working directory and prints its path.

The demo creates notebook 1 with a note, updates both in one transaction, and reads both with one query. It creates an empty notebook to show a zero count, then deletes notebook 1 and verifies that notebook 2 remains empty.

```text
Created notebook 1 with its first note.
Updated notebook 1 and note 1.
Notebook 1: Refined ideas
  Note 1: Refined idea
1: Refined ideas (notes: 1)
2: Reading (notes: 0)
Deleted notebook 1 and its notes.
Notebook 2 remains empty: Reading.
Database file: <path to the new database>
```

## How the sample is organized

- `IDbProvider` creates a connection for the selected engine.
- `Database` runs Dapper queries and writes and manages transactions.
- `NotebookService` and `NoteService` provide CRUD. The notebook service also provides transactional writes and single-query reads for notebooks with their notes or counts.
- `Program.cs` selects the provider and runs the walkthrough.

Turso and SQLite enforce the note-to-notebook relationship with a database foreign key. DuckDB uses service-level checks so the sample can delete a notebook and its notes in one transaction. Direct writes through `Database` on DuckDB bypass those checks.

## Run the regression tests

```sh
dotnet test SingleDbDotnetSample.slnx -c Release
```

The same tests run on Turso, SQLite, and DuckDB. They cover notebook CRUD, zero note counts, and rollback when creating, updating, or deleting a notebook with notes.

GitHub Actions reports the regression results in separate Turso, SQLite, and DuckDB jobs.
