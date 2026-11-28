#region Route the demo and CRUD commands

if (args.Length <= 1)
{
    return NoteSampleWorkflow.Run(args);
}

if (string.Equals(args[1], "upgrade", StringComparison.OrdinalIgnoreCase))
{
    return NotebookUpgradeWorkflow.Run(args);
}

if (string.Equals(args[1], "list-with-notebooks", StringComparison.OrdinalIgnoreCase))
{
    return NotesWithNotebooksWorkflow.Run(args);
}

if (args.Length >= 3 && string.Equals(args[1], "notebooks", StringComparison.OrdinalIgnoreCase))
{
    switch (args[2].ToLowerInvariant())
    {
        case "create-note":
            return CreateNotebookNoteWorkflow.Run(args);

        case "list-counts":
            return NotebookCountsWorkflow.Run(args);

        case "move":
            return MoveNotebookNoteWorkflow.Run(args);

        case "assign":
        case "unassign":
        case "notes":
            return NotebookNotesWorkflow.Run(args);
    }
}

return NoteCommandWorkflow.Run(args);

#endregion
