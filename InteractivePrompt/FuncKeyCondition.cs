namespace Icm;

public class FuncKeyCondition(Func<ConsoleKeyInfo, bool> func) : IKeyCondition
{
    public int CompareTo(IKeyCondition? other)
    {
        if (other is FuncKeyCondition) return 0;
        return -1;
    }

    public bool IsMatch(ConsoleKeyInfo key)
    {
        return func(key);
    }
}