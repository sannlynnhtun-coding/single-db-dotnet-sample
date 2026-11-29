#region Route the demo and CLI commands

if (args.Length <= 1)
{
    return NoteSampleWorkflow.Run(args);
}

return args[1].ToLowerInvariant() switch
{
    "upgrade" => NotebookUpgradeWorkflow.Run(args),
    "list-with-notebooks" => NotesWithNotebooksWorkflow.Run(args),
    "notebooks" when args.Length >= 3 => args[2].ToLowerInvariant() switch
    {
        "create-note" => CreateNotebookNoteWorkflow.Run(args),
        "list-counts" => NotebookCountsWorkflow.Run(args),
        "move" => MoveNotebookNoteWorkflow.Run(args),
        "assign" or "unassign" or "notes" => NotebookNotesWorkflow.Run(args),
        _ => NoteCommandWorkflow.Run(args)
    },
    _ => NoteCommandWorkflow.Run(args)
};

#endregion
