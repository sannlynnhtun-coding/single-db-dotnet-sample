namespace SingleDbDotnetSample.Storage.Notebooks;

internal sealed class NotebookAssignments(SampleDatabase database)
{
    private bool UsesDocuments => database.Provider == DatabaseProvider.LiteDb;

    public void Assign(int notebookId, int noteId)
    {
        #region Store one notebook assignment per note

        if (UsesDocuments)
        {
            database.Client.UpsertDocument("notebook_notes", new BsonDocument
            {
                ["_id"] = noteId,
                ["notebookId"] = notebookId
            });

            return;
        }

        EnsureTable();
        database.Client.Execute("""
            INSERT INTO notebook_notes (note_id, notebook_id) VALUES ($noteId, $notebookId)
            ON CONFLICT (note_id) DO UPDATE SET notebook_id = excluded.notebook_id
            """, new
        {
            noteId,
            notebookId
        });

        #endregion
    }

    public IReadOnlyList<SampleRecord> ListNotes(int notebookId)
    {
        #region Read notes in ID order using the selected engine

        if (UsesDocuments)
        {
            var links = ReadDocumentLinks(notebookId);
            if (links.Count == 0)
            {
                return [];
            }

            var ids = new BsonArray(links.Select(link => link["_id"]));
            return database.Client.Query<BsonDocument>("SELECT $ FROM notes WHERE _id IN @ids ORDER BY _id", new
                {
                    ids
                })
                .Select(note => new SampleRecord(note["_id"].AsInt32, note["text"].AsString))
                .ToArray();
        }

        EnsureTable();
        new SqlSampleStore(database.Client, SampleTable.Notes).EnsureTable();

        return database.Client.Query<(int Id, string Text)>("""
            SELECT n.id, n.text
            FROM notebook_notes AS a
            JOIN notes AS n ON n.id = a.note_id
            WHERE a.notebook_id = $notebookId
            ORDER BY n.id
            """, new
            {
                notebookId
            })
            .Select(note => new SampleRecord(note.Id, note.Text))
            .ToArray();

        #endregion
    }

    public IReadOnlyList<SampleRecord> ListUnassignedNotes()
    {
        #region Read ordered notes that have no assignment

        if (UsesDocuments)
        {
            var assignedIds = database.Client.Query<BsonDocument>("SELECT $ FROM notebook_notes")
                .Select(link => link["_id"].AsInt32)
                .ToHashSet();

            return database.CreateStore(SampleTable.Notes)
                .List()
                .Where(note => !assignedIds.Contains(note.Id))
                .ToArray();
        }

        EnsureTable();
        new SqlSampleStore(database.Client, SampleTable.Notes).EnsureTable();

        return database.Client.Query<(int Id, string Text)>("""
            SELECT n.id, n.text
            FROM notes AS n
            LEFT JOIN notebook_notes AS a ON a.note_id = n.id
            WHERE a.note_id IS NULL
            ORDER BY n.id
            """)
            .Select(note => new SampleRecord(note.Id, note.Text))
            .ToArray();

        #endregion
    }

    public bool HasNotes(int notebookId)
    {
        #region Check for an assignment before deleting a notebook

        if (UsesDocuments)
        {
            return ReadDocumentLinks(notebookId).Count > 0;
        }

        EnsureTable();

        return database.Client.Query<int>(
            "SELECT note_id FROM notebook_notes WHERE notebook_id = $notebookId LIMIT 1",
            new
            {
                notebookId
            }).Count > 0;

        #endregion
    }

    public bool Move(int sourceId, int destinationId, int noteId)
    {
        #region Update the assignment only if the source still matches

        var parameters = new
        {
            sourceId,
            destinationId,
            noteId
        };

        if (UsesDocuments)
        {
            return database.Client.Execute(
                "UPDATE notebook_notes SET notebookId = @destinationId WHERE _id = @noteId AND notebookId = @sourceId",
                parameters) > 0;
        }

        EnsureTable();

        return database.Client.Execute("""
            UPDATE notebook_notes
            SET notebook_id = $destinationId
            WHERE note_id = $noteId AND notebook_id = $sourceId
            """, parameters) > 0;

        #endregion
    }

    public bool Unassign(int notebookId, int noteId)
    {
        #region Delete only the specified notebook and note link

        var parameters = new
        {
            notebookId,
            noteId
        };

        if (UsesDocuments)
        {
            return database.Client.Execute(
                "DELETE notebook_notes WHERE _id = @noteId AND notebookId = @notebookId",
                parameters) > 0;
        }

        EnsureTable();

        return database.Client.Execute(
            "DELETE FROM notebook_notes WHERE note_id = $noteId AND notebook_id = $notebookId",
            parameters) > 0;

        #endregion
    }

    public void Remove(int noteId)
    {
        #region Remove a note's assignment when the note is deleted

        var parameters = new
        {
            noteId
        };

        if (UsesDocuments)
        {
            database.Client.Execute("DELETE notebook_notes WHERE _id = @noteId", parameters);

            return;
        }

        EnsureTable();
        database.Client.Execute("DELETE FROM notebook_notes WHERE note_id = $noteId", parameters);

        #endregion
    }

    #region Query the assignment collection and initialize the SQL table

    private IReadOnlyList<BsonDocument> ReadDocumentLinks(int notebookId) =>
        database.Client.Query<BsonDocument>("SELECT $ FROM notebook_notes WHERE notebookId = @notebookId", new
        {
            notebookId
        });

    private void EnsureTable() =>
        database.Client.Execute("""
            CREATE TABLE IF NOT EXISTS notebook_notes (
                note_id INTEGER PRIMARY KEY,
                notebook_id INTEGER NOT NULL
            )
            """);

    #endregion
}
