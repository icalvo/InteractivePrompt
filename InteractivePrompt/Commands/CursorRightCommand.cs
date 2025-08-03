namespace Icm.Commands;

public class CursorRightCommand : CommandBase 
{
    public override void Run(InteractivePromptStatus status)
    {
        if (status.InputPosition >= status.Input.Count) return;
        var (left, top) = HandleMoveRight(status);
        status.InputPosition++;
        Console.SetCursorPosition(left, top);
    }
    private static (int left, int top) HandleMoveRight(InteractivePromptStatus status)
    {
        var (pos, _) = status.GetCursorRelativePosition();
        var cursorLeftPosition = pos;
        var cursorTopPosition = Console.CursorTop;
        if (Console.CursorLeft + 1 >= Console.BufferWidth || status.Input[status.InputPosition] == '\n')
        {
            cursorLeftPosition = 0;
            cursorTopPosition = Console.CursorTop + 1;
        }
        return (cursorLeftPosition % Console.BufferWidth, cursorTopPosition);
    }
}