namespace SingleDbDotnetSample.Features.Notes.NotebookNotes.MoveNote;

internal static class MoveNotebookNoteWorkflow
{
    public static int Run(string[] args)
    {
        #region Select the database provider

        var database = SampleStoreFactory.Select(args[0], "data");
        if (database.IsFailure)
        {
            Console.Error.WriteLine($"Run: {database.Error.Code}: {database.Error.Message}");

            return 2;
        }

        #endregion

        #region Validate the source, destination, and note IDs

        var parsed = ParseMoveNotebookNote.Parse(args[3..]);
        if (parsed.IsFailure)
        {
            Console.Error.WriteLine($"Run: {parsed.Error.Code}: {parsed.Error.Message}");

            return 2;
        }

        var command = parsed.Value;
        Console.Error.WriteLine(
            $"Run: Moving note {command.NoteId} from notebook {command.SourceId} to notebook {command.DestinationId}.");

        #endregion

        #region Move the note and display the committed result

        var moved = MoveNotebookNote.Move(database.Value, command);
        if (moved.IsFailure)
        {
            Console.Error.WriteLine($"Run: {moved.Error.Code}: {moved.Error.Message}");

            return 1;
        }

        var assignment = moved.Value;
        Console.WriteLine(
            $"Moved note {assignment.NoteId} from notebook {assignment.SourceId} to notebook {assignment.DestinationId}.");

        return 0;

        #endregion
    }
}
