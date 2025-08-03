namespace Icm.Commands;

public class AutocompleteStatus : ICommandStatus
{
    public IEnumerable<string>? Completions;
    public IEnumerator<string>? WordIterator;
    public string? Completion;
    public void Reset(string cmd)
    {
        WordIterator?.Dispose();
    }
}