namespace Icm.Commands;

public class HistoryCommandStatus : ICommandStatus
{
    public int InputHistoryPosition;
    public readonly List<string> InputHistory = [];
    public void Reset(string cmd)
    {
        InputHistory.Remove(cmd);
        InputHistory.Add(cmd);
    }
}