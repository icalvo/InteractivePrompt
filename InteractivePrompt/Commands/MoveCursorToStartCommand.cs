namespace Icm.Commands;

public class MoveCursorToStartCommand : CommandBase 
{
    public override void Run(InteractivePromptStatus status)
    {
        status.InputPosition = 0;
        Console.SetCursorPosition(status.Prompt.Length, status.StartingCursorTop);
    }
}