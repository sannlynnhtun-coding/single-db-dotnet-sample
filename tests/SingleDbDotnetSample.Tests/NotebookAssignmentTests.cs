namespace SingleDbDotnetSample.Tests;

public sealed class NotebookAssignmentTests
{
    [Theory]
    [InlineData(DatabaseProvider.Turso, "turso", "notes.turso.db")]
    [InlineData(DatabaseProvider.Sqlite, "sqlite", "notes.sqlite.db")]
    [InlineData(DatabaseProvider.LiteDb, "litedb", "notes.litedb")]
    [InlineData(DatabaseProvider.DuckDb, "duckdb", "notes.duckdb")]
    public async Task DirectDeleteClearsTheCountAndReusingTheIdDoesNotRestoreTheAssignment(
        DatabaseProvider provider,
        string providerName,
        string databaseFile)
    {
        #region Create a note in a notebook through the public CLI

        using var directory = new TestDirectory();
        await SampleCli.Run(directory, providerName, "notebooks", "create", "10", "Projects");
        await SampleCli.Run(directory, providerName, "notebooks", "create-note", "10", "7", "Original");

        var before = await SampleCli.Run(directory, providerName, "notebooks", "list-counts");
        Assert.Equal("10: Projects (notes: 1)", before);

        #endregion

        #region Delete through DatabaseClient and check that the notebook is empty

        var database = new DatabaseClient(provider, Path.Combine(directory.Path, "data", databaseFile));
        var deleted = database.Execute(provider == DatabaseProvider.LiteDb
            ? "DELETE notes WHERE _id = 7"
            : "DELETE FROM notes WHERE id = 7");
        ReleasePools(provider);
        Assert.Equal(1, deleted);

        var counts = await SampleCli.Run(directory, providerName, "notebooks", "list-counts");
        var notebookNotes = await SampleCli.Run(directory, providerName, "notebooks", "notes", "10");
        Assert.Equal("10: Projects (notes: 0)", counts);
        Assert.Equal("No notes in notebook 10.", notebookNotes);

        #endregion

        #region Reuse the ID and verify that the replacement is unassigned

        InsertStandaloneNote(database, provider, 7, "Replacement");

        ReleasePools(provider);

        var notes = await SampleCli.Run(directory, providerName, "list-with-notebooks");
        var after = await SampleCli.Run(directory, providerName, "notebooks", "list-counts");
        Assert.Equal("7: Replacement (unassigned)", notes);
        Assert.Equal("10: Projects (notes: 0)", after);

        #endregion
    }

    [Theory]
    [InlineData(DatabaseProvider.Turso, "turso", "notes.turso.db")]
    [InlineData(DatabaseProvider.Sqlite, "sqlite", "notes.sqlite.db")]
    [InlineData(DatabaseProvider.LiteDb, "litedb", "notes.litedb")]
    [InlineData(DatabaseProvider.DuckDb, "duckdb", "notes.duckdb")]
    public async Task MigrationPreservesLiveLinksAndDiscardsMissingNotesAndNotebooks(
        DatabaseProvider provider,
        string providerName,
        string databaseFile)
    {
        #region Seed the previous schema with a live link and an orphan

        using var directory = new TestDirectory();
        SeedLegacyDatabase(provider, Path.Combine(directory.Path, "data", databaseFile));
        ReleasePools(provider);

        #endregion

        #region Verify the upgrade and ensure the sample upsert preserves the notebook

        await SampleCli.Run(directory, providerName, "create", "7", "Replacement");

        var counts = await SampleCli.Run(directory, providerName, "notebooks", "list-counts");
        var before = await SampleCli.Run(directory, providerName, "list-with-notebooks");
        var unassigned = await SampleCli.Run(directory, providerName, "list-unassigned");
        Assert.Equal("10: Projects (notes: 1)", counts);
        Assert.Equal(
            string.Join(Environment.NewLine,
                "1: Legacy note (notebook: Projects)",
                "7: Replacement (unassigned)",
                "8: Missing notebook (unassigned)"),
            before);
        Assert.Equal(string.Join(Environment.NewLine, "7: Replacement", "8: Missing notebook"), unassigned);

        await SampleCli.Run(directory, providerName);

        var after = await SampleCli.Run(directory, providerName, "list-with-notebooks");
        Assert.Equal(
            string.Join(Environment.NewLine,
                "1: A note from the single database sample. (notebook: Projects)",
                "7: Replacement (unassigned)",
                "8: Missing notebook (unassigned)"),
            after);

        #endregion
    }

    [Theory]
    [InlineData(DatabaseProvider.Turso, "turso", "notes.turso.db", true)]
    [InlineData(DatabaseProvider.Sqlite, "sqlite", "notes.sqlite.db", true)]
    [InlineData(DatabaseProvider.LiteDb, "litedb", "notes.litedb", true)]
    [InlineData(DatabaseProvider.DuckDb, "duckdb", "notes.duckdb", true)]
    [InlineData(DatabaseProvider.Turso, "turso", "notes.turso.db", false)]
    [InlineData(DatabaseProvider.Sqlite, "sqlite", "notes.sqlite.db", false)]
    [InlineData(DatabaseProvider.LiteDb, "litedb", "notes.litedb", false)]
    [InlineData(DatabaseProvider.DuckDb, "duckdb", "notes.duckdb", false)]
    public async Task ExplicitUpgradePreventsDirectIdReuseFromRestoringALegacyLink(
        DatabaseProvider provider,
        string providerName,
        string databaseFile,
        bool useCli)
    {
        #region Upgrade the legacy database before the first direct write

        using var directory = new TestDirectory();
        var path = Path.Combine(directory.Path, "data", databaseFile);
        SeedLegacyDatabase(provider, path, includeOriginalNote: true);
        ReleasePools(provider);

        DatabaseClient database;
        if (useCli)
        {
            var upgraded = await SampleCli.Run(directory, providerName, "upgrade");
            Assert.Equal("Notebook database is up to date.", upgraded);

            database = new DatabaseClient(provider, path);
        }
        else
        {
            database = NotebookDatabaseUpgrade.Upgrade(provider, path);
        }

        var notebookId = provider == DatabaseProvider.LiteDb
            ? Assert.Single(database.Query<BsonDocument>("SELECT $ FROM notes WHERE _id = 7"))["notebookId"].AsInt32
            : Assert.Single(database.Query<int>("SELECT notebook_id FROM notes WHERE id = 7"));
        Assert.Equal(10, notebookId);

        #endregion

        #region Delete and replace the note directly before any other sample command

        var deleted = database.Execute(provider == DatabaseProvider.LiteDb
            ? "DELETE notes WHERE _id = 7"
            : "DELETE FROM notes WHERE id = 7");
        Assert.Equal(1, deleted);

        InsertStandaloneNote(database, provider, 7, "Replacement");
        ReleasePools(provider);

        #endregion

        #region Repeat the upgrade and verify the replacement is still unassigned

        var repeated = await SampleCli.Run(directory, providerName, "upgrade");
        Assert.Equal("Notebook database is up to date.", repeated);

        var counts = await SampleCli.Run(directory, providerName, "notebooks", "list-counts");
        var unassigned = await SampleCli.Run(directory, providerName, "list-unassigned");
        Assert.Equal("10: Projects (notes: 1)", counts);
        Assert.Equal(string.Join(Environment.NewLine, "7: Replacement", "8: Missing notebook"), unassigned);

        #endregion
    }

    private static void SeedLegacyDatabase(DatabaseProvider provider, string path, bool includeOriginalNote = false)
    {
        #region Create the original notes, notebooks, and independent link records

        var database = new DatabaseClient(provider, path);
        if (provider == DatabaseProvider.LiteDb)
        {
            database.InsertDocument("notebooks", new BsonDocument
            {
                ["_id"] = 10,
                ["title"] = "Projects"
            });

            database.InsertDocument("notebook_notes", new BsonDocument
            {
                ["_id"] = 1,
                ["notebookId"] = 10
            });
            database.InsertDocument("notebook_notes", new BsonDocument
            {
                ["_id"] = 7,
                ["notebookId"] = 10
            });

            database.InsertDocument("notebook_notes", new BsonDocument
            {
                ["_id"] = 8,
                ["notebookId"] = 999
            });
        }
        else
        {
            database.Execute("CREATE TABLE notebooks (id INTEGER PRIMARY KEY, title TEXT NOT NULL)");
            database.Execute("CREATE TABLE notes (id INTEGER PRIMARY KEY, text TEXT NOT NULL)");
            database.Execute("CREATE TABLE notebook_notes (note_id INTEGER PRIMARY KEY, notebook_id INTEGER NOT NULL)");
            database.Execute("INSERT INTO notebooks VALUES (10, 'Projects')");
            database.Execute("INSERT INTO notebook_notes VALUES (1, 10), (7, 10), (8, 999)");
        }

        InsertStandaloneNote(database, provider, 1, "Legacy note");
        InsertStandaloneNote(database, provider, 8, "Missing notebook");
        if (includeOriginalNote)
        {
            InsertStandaloneNote(database, provider, 7, "Original");
        }

        #endregion
    }

    private static void InsertStandaloneNote(DatabaseClient database, DatabaseProvider provider, int id, string text)
    {
        #region Write a note through the public client without a notebook assignment

        if (provider == DatabaseProvider.LiteDb)
        {
            database.InsertDocument("notes", new BsonDocument
            {
                ["_id"] = id,
                ["text"] = text
            });

            return;
        }

        database.Execute("INSERT INTO notes (id, text) VALUES ($id, $text)", new
        {
            id,
            text
        });

        #endregion
    }

    private static void ReleasePools(DatabaseProvider provider)
    {
        #region Release file handles before starting the CLI in another process

        switch (provider)
        {
            case DatabaseProvider.Turso:
                TursoConnection.ClearAllPools();
                break;

            case DatabaseProvider.Sqlite:
                SqliteConnection.ClearAllPools();
                break;
        }

        #endregion
    }
}
