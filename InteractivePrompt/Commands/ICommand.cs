namespace Icm.Commands;

public interface ICommand
{
    void Run(InteractivePromptStatus status);
    ICommandStatus? Status { get; }
}

public interface ICommandStatus
{
    void Reset(string cmd);
}