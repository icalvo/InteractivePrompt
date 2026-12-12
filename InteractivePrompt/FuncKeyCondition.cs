namespace Icm;

public class FuncKeyCondition(string description, Func<ConsoleKeyInfo, bool> func) : IKeyCondition
{
    public bool IsMatch(ConsoleKeyInfo key) => func(key);
    public override string ToString() => description;
}
