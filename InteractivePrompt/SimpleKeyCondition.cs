namespace Icm;

public class SimpleKeyCondition(ConsoleKey key, ConsoleModifiers modifiers = ConsoleModifiers.None)
    : IKeyCondition
{
    private readonly ConsoleKey _key = key;
    private readonly ConsoleModifiers _modifiers = modifiers;

    public bool IsMatch(ConsoleKeyInfo key)
    {
        return key.Key == _key && key.Modifiers == _modifiers;
    }
    public override string ToString()
    {
        var mods = _modifiers == ConsoleModifiers.None ? "" : $"{_modifiers} ";
        return $"{mods}{_key}";
    }
}