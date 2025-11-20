namespace Icm.Commands;

public interface ICommand
{
    void Run();
    ICommandStatus Status { get; }
}