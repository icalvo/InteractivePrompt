namespace Icm;

public interface IKeyCondition
{
    bool IsMatch(ConsoleKeyInfo key);
}