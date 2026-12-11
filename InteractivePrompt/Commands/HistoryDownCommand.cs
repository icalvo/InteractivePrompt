namespace Icm.Commands;

public class HistoryDownCommand(BasicStatus mainStatus, HistoryStatus status) : CommandBase
{
    public override void Run()
    {
        if (status.InputHistoryPosition < status.InputHistory.Count - 1)
        {
            status.InputHistoryPosition += 1;
            mainStatus.Input = status.InputHistory[status.InputHistoryPosition];
            mainStatus.InputPosition = mainStatus.Input.Count;
            mainStatus.RewriteLine();
        }
        else
        {
            status.InputHistoryPosition = status.InputHistory.Count;
            mainStatus.Input = [];
            mainStatus.InputPosition = 0;
            mainStatus.RewriteLine();
        }
    }

    public override ICommandStatus Status => status;
}