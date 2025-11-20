namespace Icm.Commands;

public abstract class CommandBase : ICommand
{
    public abstract void Run();
    public abstract ICommandStatus Status { get; }
    public override string ToString() => GetType().Name[..^"Command".Length];
}