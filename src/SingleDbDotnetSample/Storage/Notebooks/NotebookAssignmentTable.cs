namespace SingleDbDotnetSample.Storage.Notebooks;

internal static class NotebookAssignmentTable
{
    #region Initialize the SQL assignment table

    public static void Ensure(DatabaseClient database) =>
        database.Execute("""
            CREATE TABLE IF NOT EXISTS notebook_notes (
                note_id INTEGER PRIMARY KEY,
                notebook_id INTEGER NOT NULL
            )
            """);

    #endregion
}
