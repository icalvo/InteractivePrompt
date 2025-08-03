namespace Icm.Commands;

public class SendCommand : CommandBase
{
    private readonly string? _command;

    public SendCommand(string? command = null)
    {
        _command = command;
    }

    public override void Run(InteractivePromptStatus status)
    {
    }
    
    public string GetCommand(InteractivePromptStatus status)
    {
        string cmd;
        if (_command != null)
        {
            cmd = _command;
        }
        else
        { 
            var newlines = status.Input.Count(a => a == '\n') > status.Input.Count / Console.BufferWidth
                ? status.Input.Count(a => a == '\n')
                : status.Input.Count / Console.BufferWidth;
            // Console.SetCursorPosition(prompt.Length, _startingCursorTop + newlines + 1);
            for (int i = 0; i < newlines + 1; i++)
            {
                Console.WriteLine();
            }

            // Console.SetCursorPosition(prompt.Length, Console.CursorTop);

            cmd = string.Concat(status.Input);
        }
        return cmd;
    }
}