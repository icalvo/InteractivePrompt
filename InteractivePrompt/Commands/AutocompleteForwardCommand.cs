namespace Icm.Commands;
public class AutocompleteForwardCommand(BasicStatus mainStatus, AutocompleteStatus status)
    : AutocompleteCommandBase(mainStatus, status)
{
    public override void Run()
    {
        RunAutocomplete(isForwardDirection:true);
    }
}