namespace Icm.Commands;

public class ExecuteCommand(BasicStatus mainStatus, string? presetCommand = null) : CommandBase
{
    public override void Run()
    {
    }

    public override ICommandStatus Status => mainStatus;

    public string GetCommand()
    {
        string cmd;
        if (presetCommand != null)
        {
            cmd = presetCommand;
        }
        else
        { 
            var newlines = mainStatus.GetNewlines();
            for (int i = 0; i < newlines + 1; i++)
            {
                Console.WriteLine();
            }

            cmd = string.Concat(mainStatus.Input);
        }
        return cmd;
    }

    public override string ToString() => $"Execute {presetCommand ?? "<INPUT_LINE>"}";
}