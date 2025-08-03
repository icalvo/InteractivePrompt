namespace Icm.Commands;

public class DeleteCharToTheRightCommand : CommandBase 
{
    public override void Run(InteractivePromptStatus status)
    {
        if (status.InputPosition >= status.Input.Count) return;
        status.Input.RemoveAt(status.InputPosition);
        status.ClearLine();
        status.RewriteLine();
    }
}