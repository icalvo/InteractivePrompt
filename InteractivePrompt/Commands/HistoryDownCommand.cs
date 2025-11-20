namespace Icm.Commands;

public class HistoryDownCommand(BasicStatus mainStatus, HistoryStatus status) : CommandBase
{
    public override void Run()
    {
        if (status.InputHistoryPosition < status.InputHistory.Count - 1)
        {
            status.InputHistoryPosition += 1;
            mainStatus.ClearLine();

            // ToList() so we make a copy and don't use the reference in the list
            mainStatus.Input = status.InputHistory[status.InputHistoryPosition];
            mainStatus.RewriteLine();
            mainStatus.InputPosition = mainStatus.Input.Count;
        }
        else
        {
            status.InputHistoryPosition = status.InputHistory.Count;
            mainStatus.ClearLine();
            Console.SetCursorPosition(mainStatus.Prompt.Length, Console.CursorTop);
            mainStatus.Input = [];
            mainStatus.InputPosition = 0;
        }
    }

    public override ICommandStatus Status => status;
}