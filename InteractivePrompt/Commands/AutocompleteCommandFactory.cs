namespace Icm.Commands;

public class AutocompleteCommandFactory
{
    public AutocompleteCommandFactory()
    {
        var status = new AutocompleteStatus();
        ForwardCommand = new AutocompleteForwardCommand(status);
        BackwardCommand = new AutocompleteBackwardCommand(status);
    }
    public AutocompleteForwardCommand ForwardCommand { get; }
    public AutocompleteBackwardCommand BackwardCommand { get; }
}