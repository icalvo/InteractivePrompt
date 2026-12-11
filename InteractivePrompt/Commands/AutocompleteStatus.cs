namespace Icm.Commands;

public class AutocompleteStatus : ICommandStatus
{
    public IEnumerable<string>? Completions { get; set; }

    public IEnumerator<string>? WordIterator { get; set; }

    public string? Completion { get; set; }

    public void Start()
    {
    }

    public void Reset(string output)
    {
        WordIterator?.Dispose();
    }

    public static KeyMap[] DefaultKeyMap(AutocompleteStatus ac, BasicStatus ms) =>
    [
        new(ConsoleKey.Tab, new AutocompleteForwardCommand(ms, ac)),
        new(ConsoleModifiers.Shift, ConsoleKey.Tab, new AutocompleteBackwardCommand(ms, ac)),
    ];
}