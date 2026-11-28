#region Run the demo or a note command

return args.Length <= 1 ? NoteSampleWorkflow.Run(args) : NoteCommandWorkflow.Run(args);

#endregion
