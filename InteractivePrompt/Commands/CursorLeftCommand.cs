namespace Icm.Commands;

public class CursorLeftCommand(BasicStatus mainStatus) : CommandBase
{
    public override void Run()
    {
        mainStatus.DecrementPositionBy(1);
    }


    public override ICommandStatus Status => mainStatus;
}