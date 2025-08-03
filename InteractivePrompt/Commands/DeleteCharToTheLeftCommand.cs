namespace Icm.Commands;

public class DeleteCharToTheLeftCommand : CommandBase 
{
    public override void Run(InteractivePromptStatus status)
    {
        if (status.InputPosition <= 0) return;
        status.InputPosition--;
        status.Input.RemoveAt(status.InputPosition);
        status.ClearLine();
        status.RewriteLine();
    }
}