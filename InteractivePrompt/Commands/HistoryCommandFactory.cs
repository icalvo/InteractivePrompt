namespace Icm.Commands;

public class HistoryCommandFactory
{
    public HistoryCommandFactory()
    {
        var status = new HistoryCommandStatus();
        UpCommand = new HistoryUpCommand(status);
        DownCommand = new HistoryDownCommand(status);
    }
    public HistoryUpCommand UpCommand { get; }
    public HistoryDownCommand DownCommand { get; }
}