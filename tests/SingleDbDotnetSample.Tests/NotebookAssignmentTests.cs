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

        if (provider == DatabaseProvider.LiteDb)
        {
            database.InsertDocument("notes", new BsonDocument
            {
                ["_id"] = 7,
                ["text"] = "Replacement"
            });
        }
        else
        {
            database.Execute("INSERT INTO notes (id, text) VALUES (7, 'Replacement')");
        }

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
    public async Task MigrationPreservesLiveLinksAndDropsLinksToDeletedNotes(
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
        Assert.Equal("10: Projects (notes: 1)", counts);
        Assert.Equal(
            string.Join(Environment.NewLine, "1: Legacy note (notebook: Projects)", "7: Replacement (unassigned)"),
            before);

        await SampleCli.Run(directory, providerName);

        var after = await SampleCli.Run(directory, providerName, "list-with-notebooks");
        Assert.Equal(
            string.Join(Environment.NewLine,
                "1: A note from the single database sample. (notebook: Projects)",
                "7: Replacement (unassigned)"),
            after);

        #endregion
    }

    private static void SeedLegacyDatabase(DatabaseProvider provider, string path)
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
            database.InsertDocument("notes", new BsonDocument
            {
                ["_id"] = 1,
                ["text"] = "Legacy note"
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

            return;
        }

        database.Execute("CREATE TABLE notebooks (id INTEGER PRIMARY KEY, title TEXT NOT NULL)");
        database.Execute("CREATE TABLE notes (id INTEGER PRIMARY KEY, text TEXT NOT NULL)");
        database.Execute("CREATE TABLE notebook_notes (note_id INTEGER PRIMARY KEY, notebook_id INTEGER NOT NULL)");
        database.Execute("INSERT INTO notebooks VALUES (10, 'Projects')");
        database.Execute("INSERT INTO notes VALUES (1, 'Legacy note')");
        database.Execute("INSERT INTO notebook_notes VALUES (1, 10), (7, 10)");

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
