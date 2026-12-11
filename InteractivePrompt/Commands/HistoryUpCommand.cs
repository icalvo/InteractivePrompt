namespace Icm.Commands;

public class HistoryUpCommand(BasicStatus mainStatus, HistoryStatus historyStatus) : CommandBase
{
    public override void Run()
    {
        
        if (historyStatus.InputHistoryPosition > 0)
        {
            historyStatus.InputHistoryPosition--;
            mainStatus.Input = historyStatus.InputHistory[historyStatus.InputHistoryPosition];
            mainStatus.InputPosition = mainStatus.Input.Count;
            mainStatus.RewriteLine();
        }
    }

    public override ICommandStatus Status => historyStatus;
}