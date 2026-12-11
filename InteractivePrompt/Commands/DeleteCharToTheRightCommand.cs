namespace Icm.Commands;

public class DeleteCharToTheRightCommand(BasicStatus mainStatus) : CommandBase
{
    public override void Run()
    {
        if (mainStatus.InputPosition >= mainStatus.Input.Count) return;
        mainStatus.Input.RemoveAt(mainStatus.InputPosition);
        mainStatus.RewriteLine();
    }

    public override ICommandStatus Status => mainStatus;
}