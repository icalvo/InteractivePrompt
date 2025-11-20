namespace Icm.Commands;

public class HistoryStatus : ICommandStatus
{
    public int InputHistoryPosition;
    public readonly List<string> InputHistory = [];
    public void Start()
    {
        InputHistoryPosition = InputHistory.Count;
    }

    public void Reset(string output)
    {
        InputHistory.Remove(output);
        InputHistory.Add(output);
    }
    
    public static KeyMap[] DefaultKeyMap(BasicStatus ms, HistoryStatus hs)
    {
        return [
            new KeyMap(ConsoleKey.UpArrow, new HistoryUpCommand(ms, hs)),
            new KeyMap(ConsoleModifiers.Control, ConsoleKey.K, new HistoryUpCommand(ms, hs)),
            new KeyMap(ConsoleKey.DownArrow, new HistoryDownCommand(ms, hs)),
            new KeyMap(ConsoleModifiers.Control, ConsoleKey.J, new HistoryDownCommand(ms, hs))];
    }
}