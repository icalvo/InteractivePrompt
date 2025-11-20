namespace Icm.Commands;

public class MoveCursorToEndCommand(BasicStatus mainStatus) : CommandBase
{
    public override void Run()
    {
        mainStatus.IncrementPositionTo(mainStatus.Input.Count);
    }

    public override ICommandStatus Status => mainStatus;
}