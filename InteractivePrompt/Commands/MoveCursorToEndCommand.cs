namespace Icm.Commands;

public class MoveCursorToEndCommand : CommandBase 
{
    public override void Run(InteractivePromptStatus status)
    {
        status.InputPosition = status.Input.Count;
        var cursorLeft = 0;
        var cursorTop = status.StartingCursorTop;
        if ((status.InputPosition + status.Prompt.Length) / Console.BufferWidth > 0)
        {
            cursorTop += (status.InputPosition + status.Prompt.Length) / Console.BufferWidth;
            cursorLeft = (status.InputPosition + status.Prompt.Length) % Console.BufferWidth;
        }
        Console.SetCursorPosition(cursorLeft, cursorTop);
    }
}