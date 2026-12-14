namespace Icm.Commands;

[Obsolete("Use ReturnCommand instead.")]
public class ExecuteCommand(BasicStatus mainStatus, string? presetCommand = null)
    : ReturnCommand(mainStatus, presetCommand);
