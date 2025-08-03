using System.Diagnostics;
using System.Runtime.CompilerServices;
using Icm.Commands;

namespace Icm;

public class ComboParser
{
    private readonly Combo[] _combos;

    public ComboParser(params IEnumerable<Combo> combos)
    {
        var comboArray = combos as Combo[] ?? combos.ToArray();
        // var unmappedCommands = Enum.GetValues<InteractivePromptCommandKind>()
        //     .Except(comboArray.Select(x => x.Command.CommandKind))
        //     .ToArray();
        // if (unmappedCommands.Length > 0)
        //     throw new ArgumentException("The following commands are not mapped: " + string.Join(", ", unmappedCommands), nameof(combos));
        _combos = comboArray;
    }

    public static ComboParser Default(string quitCommand)
    {
        var hcf = new HistoryCommandFactory(); 
        var acf = new AutocompleteCommandFactory();
        return new ComboParser(
            new Combo(ConsoleKey.LeftArrow, new CursorLeftCommand()),
            new Combo(ConsoleModifiers.Control, ConsoleKey.H, new CursorLeftCommand()),
            new Combo(ConsoleKey.RightArrow, new CursorRightCommand()),
            new Combo(ConsoleModifiers.Control, ConsoleKey.L, new CursorRightCommand()),
            new Combo(ConsoleKey.Home, new MoveCursorToStartCommand()),
            new Combo(ConsoleModifiers.Control, ConsoleKey.S, new MoveCursorToStartCommand()),
            new Combo(ConsoleKey.End, new MoveCursorToEndCommand()),
            new Combo(ConsoleModifiers.Control, ConsoleKey.E, new MoveCursorToEndCommand()),
            new Combo(ConsoleKey.Delete, new DeleteCharToTheRightCommand()),
            new Combo(ConsoleKey.UpArrow, hcf.UpCommand),
            new Combo(ConsoleModifiers.Control, ConsoleKey.K, hcf.UpCommand),
            new Combo(ConsoleKey.DownArrow, hcf.DownCommand),
            new Combo(ConsoleModifiers.Control, ConsoleKey.J, hcf.DownCommand),
            new Combo(ConsoleKey.Backspace, new DeleteCharToTheLeftCommand()),
            new Combo(ConsoleKey.Escape, new SendCommand(quitCommand)),
            new Combo(ConsoleKey.Enter, new SendCommand()),
            new Combo(ConsoleKey.Tab, acf.ForwardCommand),
            new Combo(ConsoleModifiers.Shift, ConsoleKey.Tab, acf.BackwardCommand),
            new Combo(ConsoleModifiers.Shift, ConsoleKey.Enter, new InsertCharacterCommand('\n'))
        );
    }

    public ICommand? ReadCombo()
    {
        var candidates = _combos;
        var index = 0;
        while (true)
        {
            var key = Console.ReadKey(true);
            var mod = key.Modifiers == ConsoleModifiers.None ? "" : key.Modifiers + " ";
            Debug.WriteLine($"READ KEY: {mod}{key.Key}");
            candidates = candidates.Where(c => c.KeyConditions.ElementAtOrDefault(index)?.IsMatch(key) ?? false)
                .ToArray();
            if (candidates.Length == 1 && candidates[0].KeyConditions.Length == index + 1)
            {
                var command = candidates[0].Command;
                Debug.WriteLine($"FOUND: {command}");
                return command;
            }

            if (candidates.Length == 0)
            {
                if (index == 0 && key.KeyChar != 0)
                {
                    var command = new InsertCharacterCommand(key.KeyChar);
                    Debug.WriteLine($"NOT FOUND, INTERPRETED AS INSERT CHAR: {command}");
                    return command;
                }

                Debug.WriteLine("NOT FOUND, NOOP");
                return null;
            }
            Debug.WriteLine("STILL CANDIDATES, READING NEXT KEY");
            index++;
        }
    }

    public void NotifySendToStatuses(string cmd)
    {
        IEnumerable<ICommandStatus> statuses = _combos
            .Select(x => x.Command.Status)
            .WithoutNulls()
            .Distinct(ReferenceEqualityComparer<ICommandStatus>.Default);
        foreach (var commandStatus in statuses)
        {
            commandStatus.Reset(cmd);
        }
    }

    private sealed class ReferenceEqualityComparer<T> : IEqualityComparer<T> where T : class
    {
        public static IEqualityComparer<T> Default { get; } = new ReferenceEqualityComparer<T>();

        public bool Equals(T x, T y) => ReferenceEquals(x, y);
        public int GetHashCode(T obj) => RuntimeHelpers.GetHashCode(obj);
    }
}

public static class EnumerableExtensions
{
    public static IEnumerable<T> WithoutNulls<T>(this IEnumerable<T?> source) where T : class
    {
        return source.Where(x => x != null)!;
    }
}