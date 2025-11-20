namespace Icm.Commands;

public class MoveCursorToStartCommand(BasicStatus mainStatus) : CommandBase
{
    public override void Run()
    {
        mainStatus.DecrementPositionTo(0);
    }

    public override ICommandStatus Status => mainStatus;
}