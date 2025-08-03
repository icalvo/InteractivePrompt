namespace Icm.Commands;

public class HistoryDownCommand : CommandBase 
{
    private readonly HistoryCommandStatus _status;

    public HistoryDownCommand(HistoryCommandStatus status)
    {
        _status = status;
    }

    public override void Run(InteractivePromptStatus status)
    {
        if (_status.InputHistoryPosition < _status.InputHistory.Count - 1)
        {
            _status.InputHistoryPosition += 1;
            status.ClearLine();

            // ToList() so we make a copy and don't use the reference in the list
            status.Input = _status.InputHistory[_status.InputHistoryPosition].ToList();
            status.RewriteLine();
            status.InputPosition = status.Input.Count;
        }
        else
        {
            _status.InputHistoryPosition = _status.InputHistory.Count;
            status.ClearLine();
            Console.SetCursorPosition(status.Prompt.Length, Console.CursorTop);
            status.Input = [];
            status.InputPosition = 0;
        }
    }
}