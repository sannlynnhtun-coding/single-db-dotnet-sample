namespace SingleDbDotnetSample.Tests;

public sealed class NotebookTests
{
    [Theory]
    [InlineData("turso")]
    [InlineData("sqlite")]
    [InlineData("duckdb")]
    public void NotebookCrudPersistsChanges(string provider)
    {
        #region Create and read a notebook

        using var sample = new TestDatabase(provider);
        var notebooks = sample.Notebooks;
        Assert.Empty(notebooks.List());

        notebooks.Create(new Notebook(1, "Draft"));

        Assert.Equal("Draft", notebooks.Get(1));
        Assert.Equal((1, "Draft"), Assert.Single(notebooks.List()));

        #endregion

        #region Update and delete the notebook

        Assert.True(notebooks.Update(new Notebook(1, "Renamed")));
        Assert.Equal("Renamed", notebooks.Get(1));

        Assert.True(notebooks.Delete(1));
        Assert.False(notebooks.Delete(1));
        Assert.Null(notebooks.Get(1));
        Assert.Empty(notebooks.List());

        #endregion
    }

    [Theory]
    [InlineData("turso")]
    [InlineData("sqlite")]
    [InlineData("duckdb")]
    public void NoteCountsIncludeEmptyNotebooksAndKeepIdenticalTitlesSeparate(string provider)
    {
        #region Create notebooks out of order with different note counts

        using var sample = new TestDatabase(provider);
        var notebooks = sample.Notebooks;
        Assert.Empty(notebooks.ListWithNoteCounts());

        notebooks.CreateWithNotes(new Notebook(3, "Shared title"), [(7, "First"), (8, "Second")]);
        notebooks.Create(new Notebook(2, "Shared title"));
        notebooks.CreateWithNotes(new Notebook(1, "Other"), [(9, "Third")]);

        #endregion

        #region Verify notebook order, grouping, and the zero count

        Assert.Equal(
            new[] { (1, "Other", 1L), (2, "Shared title", 0L), (3, "Shared title", 2L) },
            notebooks.ListWithNoteCounts());

        #endregion
    }

    [Theory]
    [InlineData("turso")]
    [InlineData("sqlite")]
    [InlineData("duckdb")]
    public void FailedCreateRollsBackTheNotebookAndEarlierNotes(string provider)
    {
        #region Force the second note insert to fail

        using var sample = new TestDatabase(provider);
        var notebooks = sample.Notebooks;
        notebooks.CreateWithNotes(new Notebook(1, "Existing"), [(7, "Existing note")]);

        Assert.ThrowsAny<DbException>(() =>
            notebooks.CreateWithNotes(new Notebook(2, "New"), [(8, "First insert"), (7, "Duplicate")]));

        #endregion

        #region Verify the original data and retry with the rolled-back IDs

        Assert.Null(notebooks.Get(2));
        Assert.Empty(sample.Notes.List(2));
        Assert.Equal("Existing note", sample.Notes.Get(1, 7));

        notebooks.CreateWithNotes(new Notebook(2, "Retry"), [(8, "First insert")]);

        Assert.Equal("Retry", notebooks.Get(2));
        Assert.Equal("First insert", sample.Notes.Get(2, 8));

        #endregion
    }

    [Theory]
    [InlineData("turso")]
    [InlineData("sqlite")]
    [InlineData("duckdb")]
    public void FailedUpdateRollsBackTheTitleAndEarlierNoteChanges(string provider)
    {
        #region Force an update to fail after changing a valid note

        using var sample = new TestDatabase(provider);
        var notebooks = sample.Notebooks;
        notebooks.CreateWithNotes(new Notebook(1, "Original"), [(7, "First")]);
        notebooks.CreateWithNotes(new Notebook(2, "Other"), [(8, "Other note")]);

        Assert.Throws<InvalidOperationException>(() =>
            notebooks.UpdateWithNotes(new Notebook(1, "Changed"), [(7, "Changed"), (8, "Wrong notebook")]));

        #endregion

        #region Verify both notebooks retain their original data

        Assert.Equal("Original", notebooks.Get(1));
        Assert.Equal("First", sample.Notes.Get(1, 7));
        Assert.Equal("Other note", sample.Notes.Get(2, 8));

        #endregion
    }

    [Theory]
    [InlineData("turso")]
    [InlineData("sqlite")]
    [InlineData("duckdb")]
    public void FailedDeleteRestoresNotesAndKeepsTheNotebook(string provider)
    {
        #region Make the notebook delete fail after the note delete

        using var sample = new TestDatabase(provider);
        var notebooks = sample.Notebooks;
        notebooks.CreateWithNotes(new Notebook(1, "Keep"), [(7, "First"), (8, "Second")]);
        sample.Database.Execute("CREATE TABLE holds (id INTEGER PRIMARY KEY, notebook_id INTEGER REFERENCES notebooks(id))");
        sample.Database.Execute("INSERT INTO holds VALUES (1, 1)");

        Assert.ThrowsAny<DbException>(() => notebooks.DeleteWithNotes(1));

        #endregion

        #region Verify the rollback and confirm deletion succeeds after removing the hold

        Assert.Equal("Keep", notebooks.Get(1));
        Assert.Equal(new[] { (7, "First"), (8, "Second") }, sample.Notes.List(1));

        sample.Database.Execute("DELETE FROM holds WHERE id = 1");
        notebooks.DeleteWithNotes(1);

        Assert.Null(notebooks.Get(1));
        Assert.Empty(sample.Notes.List(1));

        #endregion
    }

    private sealed class TestDatabase : IDisposable
    {
        private readonly string provider;
        private readonly DirectoryInfo directory;

        #region Create an isolated database and initialize the services

        public TestDatabase(string provider)
        {
            this.provider = provider;
            directory = Directory.CreateTempSubdirectory("notebook-tests-");
            var path = Path.Combine(directory.FullName, "notebooks.db");
            IDbProvider engine = provider switch
            {
                "turso" => new TursoProvider(path),
                "sqlite" => new SqliteProvider(path),
                "duckdb" => new DuckDbProvider(path),
                _ => throw new ArgumentOutOfRangeException(nameof(provider))
            };

            Database = new Database(engine);
            Notebooks = new NotebookService(Database);
            Notes = new NoteService(Database);
            Notebooks.Initialize();
        }

        public Database Database { get; }

        public NotebookService Notebooks { get; }

        public NoteService Notes { get; }

        #endregion

        public void Dispose()
        {
            #region Release pooled file handles and remove the temporary database

            switch (provider)
            {
                case "turso":
                    TursoConnection.ClearAllPools();
                    break;

                case "sqlite":
                    SqliteConnection.ClearAllPools();
                    break;
            }

            directory.Delete(recursive: true);

            #endregion
        }
    }
}
