namespace SingleDbDotnetSample.Storage.Notebooks;

internal static class NoteNotebookSchema
{
    public static void Ensure(SampleDatabase database)
    {
        #region Choose the migration for the active database

        if (database.Provider == DatabaseProvider.LiteDb)
        {
            MigrateDocuments(database.Client);

            return;
        }

        new SqlSampleStore(database.Client, SampleTable.Notes).EnsureTable();
        var columns = database.Client.Query<(int Ordinal, string Name)>("PRAGMA table_info('notes')");
        if (!columns.Any(column => column.Name == "notebook_id"))
        {
            MigrateSql(database.Client);
        }

        #endregion
    }

    private static void MigrateSql(DatabaseClient client)
    {
        #region Move existing links onto their notes and retire the old table

        client.Execute("ALTER TABLE notes ADD COLUMN notebook_id INTEGER");
        var legacyTables = client.Query<string>("SELECT name FROM sqlite_master WHERE type = 'table' AND name = 'notebook_notes'");
        if (legacyTables.Count == 0)
        {
            return;
        }

        new SqlSampleStore(client, SampleTable.Notebooks).EnsureTable();

        client.Execute("""
            UPDATE notes
            SET notebook_id = (
                SELECT link.notebook_id
                FROM notebook_notes AS link
                JOIN notebooks AS notebook ON notebook.id = link.notebook_id
                WHERE link.note_id = notes.id
            )
            WHERE id IN (SELECT note_id FROM notebook_notes)
            """);
        client.Execute("DROP TABLE notebook_notes");

        #endregion
    }

    private static void MigrateDocuments(DatabaseClient client)
    {
        #region Move links onto notes that still exist and retire the old collection

        var links = client.Query<BsonDocument>("SELECT $ FROM notebook_notes");
        if (links.Count == 0)
        {
            return;
        }

        var notebookIds = client.Query<BsonDocument>("SELECT $ FROM notebooks")
            .Select(notebook => notebook["_id"].AsInt32)
            .ToHashSet();

        foreach (var link in links)
        {
            var notebookId = link["notebookId"].AsInt32;
            if (!notebookIds.Contains(notebookId))
            {
                continue;
            }

            client.Execute("UPDATE notes SET notebookId = @notebookId WHERE _id = @noteId", new
            {
                notebookId,
                noteId = link["_id"].AsInt32
            });
        }

        // LiteDB cannot drop a collection inside an explicit transaction.
        client.Execute("DELETE notebook_notes");

        #endregion
    }
}
