using Icm.Commands;

namespace Icm;

public record KeyMap(ICommand Command, params IKeyCondition[] KeyConditions)
{
    public KeyMap(IKeyCondition keyCondition, ICommand command) : this(command, keyCondition) {}
    public KeyMap(ConsoleKey key, ICommand command) : this(command, new SimpleKeyCondition(key)) {}
    
    public KeyMap(ConsoleModifiers modifiers, ConsoleKey key, ICommand command) : this(command, new SimpleKeyCondition(key, modifiers)) {}
    public override string ToString()
    {
        return $"{string.Join(",", KeyConditions)} => {Command}";
    }
}