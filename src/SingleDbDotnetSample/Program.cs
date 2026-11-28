#region Route the demo and CRUD commands

if (args.Length <= 1)
{
    return NoteSampleWorkflow.Run(args);
}

if (args.Length >= 3 &&
    string.Equals(args[1], "notebooks", StringComparison.OrdinalIgnoreCase) &&
    string.Equals(args[2], "create-note", StringComparison.OrdinalIgnoreCase))
{
    return CreateNotebookNoteWorkflow.Run(args);
}

if (args.Length >= 3 &&
    string.Equals(args[1], "notebooks", StringComparison.OrdinalIgnoreCase) &&
    (string.Equals(args[2], "assign", StringComparison.OrdinalIgnoreCase) ||
     string.Equals(args[2], "unassign", StringComparison.OrdinalIgnoreCase) ||
     string.Equals(args[2], "notes", StringComparison.OrdinalIgnoreCase)))
{
    return NotebookNotesWorkflow.Run(args);
}

return NoteCommandWorkflow.Run(args);

#endregion
