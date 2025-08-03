namespace Icm.Commands;

public class CursorLeftCommand : CommandBase
{
    public override void Run(InteractivePromptStatus status)
    {
        if (status.InputPosition <= 0) return;
        status.InputPosition--;
        var (left, top) = HandleMoveLeft(status);
        Console.SetCursorPosition(left, top);
    }
    private static (int left, int top) HandleMoveLeft(InteractivePromptStatus status)
    {
        var (pos, _) = status.GetCursorRelativePosition();
        var cursorLeftPosition = pos;
        var cursorTopPosition = Console.CursorTop;

        if (status.GetCurrentLineForInput() == 0)
            cursorLeftPosition = pos % Console.BufferWidth ;

        if (Console.CursorLeft == 0)
            cursorTopPosition = Console.CursorTop - 1;
            
        return (cursorLeftPosition, cursorTopPosition);
    }
}