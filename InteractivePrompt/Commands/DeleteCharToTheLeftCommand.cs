namespace Icm.Commands;

public class DeleteCharToTheLeftCommand(BasicStatus mainStatus) : CommandBase
{
    public override void Run()
    {
        if (mainStatus.InputPosition <= 0) return;
        mainStatus.InputPosition--;
        mainStatus.Input.RemoveAt(mainStatus.InputPosition);
        mainStatus.ClearLine();
        mainStatus.RewriteLine();
    }

    public override ICommandStatus Status => mainStatus;
}