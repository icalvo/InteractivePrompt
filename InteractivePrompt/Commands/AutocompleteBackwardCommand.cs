namespace Icm.Commands;

public class AutocompleteBackwardCommand(BasicStatus mainStatus, AutocompleteStatus status)
    : AutocompleteCommandBase(mainStatus, status)
{
    public override void Run()
    {
        RunAutocomplete(isForwardDirection:true);
    }
}