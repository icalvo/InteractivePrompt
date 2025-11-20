namespace Icm.Commands;

public class CursorRightCommand(BasicStatus mainStatus) : CommandBase
{
    public override void Run()
    {
        mainStatus.IncrementPositionBy(1);
    }

    public override ICommandStatus Status => mainStatus;
}