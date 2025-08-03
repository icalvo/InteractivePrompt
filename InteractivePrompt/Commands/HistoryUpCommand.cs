namespace Icm.Commands;

public class HistoryUpCommand : CommandBase
{
    private readonly HistoryCommandStatus _historyStatus;

    public HistoryUpCommand(HistoryCommandStatus historyStatus)
    {
        _historyStatus = historyStatus;
    }

    public override void Run(InteractivePromptStatus status)
    {
        
        if (_historyStatus.InputHistoryPosition > 0)
        {
            _historyStatus.InputHistoryPosition--;
            status.ClearLine();

            // ToList() so we make a copy and don't use the reference in the list
            status.Input = _historyStatus.InputHistory[_historyStatus.InputHistoryPosition].ToList();
            status.RewriteLine();
            status.InputPosition = status.Input.Count;
        }
    }
}