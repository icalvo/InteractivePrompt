namespace Icm.Commands;

public class AutocompleteStatus : ICommandStatus
{
    public IEnumerable<string>? Completions;
    public IEnumerator<string>? WordIterator;
    public string? Completion;

    public void Start()
    {
    }

    void ICommandStatus.Reset(string output)
    {
        WordIterator?.Dispose();
    }
    public static KeyMap[] DefaultKeyMap(AutocompleteStatus ac, BasicStatus ms)
    {
        return [
            new KeyMap(ConsoleKey.Tab, new AutocompleteForwardCommand(ms, ac)),
            new KeyMap(ConsoleModifiers.Shift, ConsoleKey.Tab, new AutocompleteBackwardCommand(ms, ac))
        ];
    }
}