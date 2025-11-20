namespace Icm.Commands;

public interface ICommandStatus
{
    void Start();
    void Reset(string output);
}