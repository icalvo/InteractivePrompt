namespace Icm.Commands;
public class AutocompleteForwardCommand : AutocompleteCommandBase
{
    public AutocompleteForwardCommand(AutocompleteStatus status) : base(status)
    {
    }

    public override void Run(InteractivePromptStatus status)
    {
        RunAutocomplete(status, isForwardDirection:true);
    }
}