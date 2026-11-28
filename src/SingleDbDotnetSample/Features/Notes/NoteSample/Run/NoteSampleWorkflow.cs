namespace SingleDbDotnetSample.Features.Notes.NoteSample.Run;

internal static class NoteSampleWorkflow
{
    public static int Run(string[] args)
    {
        #region Select the database strategy

        var selection = SelectNoteStore.Select(args);
        if (selection.IsFailure)
        {
            Console.Error.WriteLine($"Run: {selection.Error.Code}: {selection.Error.Message}");
            Console.Error.WriteLine("Usage: dotnet run --project src/SingleDbDotnetSample -- <turso|sqlite|litedb|duckdb>");

            return 2;
        }

        Console.WriteLine($"Run: Using {args[0].ToLowerInvariant()}. Saving the sample note.");

        #endregion

        #region Save the sample note and display the query results

        var saved = SaveSampleNote.Save(selection.Value);
        if (saved.IsFailure)
        {
            Console.Error.WriteLine($"Run: {saved.Error.Code}: {saved.Error.Message}");

            return 1;
        }

        Console.WriteLine($"Run: Read {saved.Value.Count} note(s).");
        foreach (var note in saved.Value)
        {
            Console.WriteLine($"{note.Id}: {note.Text}");
        }

        return 0;

        #endregion
    }
}
