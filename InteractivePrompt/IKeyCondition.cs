namespace Icm;

public interface IKeyCondition : IComparable<IKeyCondition>
{
    bool IsMatch(ConsoleKeyInfo key);
}