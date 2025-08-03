namespace Icm.Commands;

public class AutocompleteBackwardCommand : AutocompleteCommandBase
{
    public AutocompleteBackwardCommand(AutocompleteStatus status) : base(status)
    {
    }

    public override void Run(InteractivePromptStatus status)
    {
        RunAutocomplete(status, isForwardDirection:true);
    }
}