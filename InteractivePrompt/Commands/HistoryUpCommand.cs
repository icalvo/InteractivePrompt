namespace Icm.Commands;

public class HistoryUpCommand(BasicStatus mainStatus, HistoryStatus historyStatus) : CommandBase
{
    public override void Run()
    {
        
        if (historyStatus.InputHistoryPosition > 0)
        {
            historyStatus.InputHistoryPosition--;
            mainStatus.ClearLine();

            // ToList() so we make a copy and don't use the reference in the list
            mainStatus.Input = historyStatus.InputHistory[historyStatus.InputHistoryPosition];
            mainStatus.RewriteLine();
            mainStatus.InputPosition = mainStatus.Input.Count;
        }
    }

    public override ICommandStatus Status => historyStatus;
}