using Icm.Commands;

namespace Icm;

public record Combo(IKeyCondition[] KeyConditions, ICommand Command)
{
    public Combo(ConsoleKey key, ICommand command) : this([
        new SimpleKeyCondition(key)
    ], command) {}
    
    public Combo(ConsoleModifiers modifiers, ConsoleKey key, ICommand command) : this([
        new SimpleKeyCondition(key, modifiers)
    ], command) {}
}