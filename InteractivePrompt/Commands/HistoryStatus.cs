namespace Icm.Commands;

public class HistoryStatus : ICommandStatus
{
    public int InputHistoryPosition { get; set; }

    public List<string> InputHistory { get; } = [];

    public void Start()
    {
        InputHistoryPosition = InputHistory.Count;
    }

    public void Reset(string output)
    {
        InputHistory.Remove(output);
        InputHistory.Add(output);
    }

    public static KeyMap[] DefaultKeyMap(BasicStatus ms, HistoryStatus hs) =>
    [
        new(ConsoleKey.UpArrow, new HistoryUpCommand(ms, hs)),
        new(ConsoleModifiers.Control, ConsoleKey.K, new HistoryUpCommand(ms, hs)),
        new(ConsoleKey.DownArrow, new HistoryDownCommand(ms, hs)),
        new(ConsoleModifiers.Control, ConsoleKey.J, new HistoryDownCommand(ms, hs)),
    ];
}