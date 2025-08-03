namespace Icm.Commands;

public abstract class CommandBase : ICommand
{
    public abstract void Run(InteractivePromptStatus status);
    public virtual ICommandStatus? Status => null;
}