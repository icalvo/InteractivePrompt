using System.Diagnostics;
using System.Runtime.CompilerServices;
using Icm.Commands;

namespace Icm;

public class InteractivePrompt
{
    private readonly KeyMap[] _keyMaps;
    private readonly ICommandStatus[] _statuses;

    public InteractivePrompt(params IEnumerable<KeyMap> keyMaps)
    {
        var keyMapArray = keyMaps as KeyMap[] ?? keyMaps.ToArray();
        // var unmappedCommands = Enum.GetValues<InteractivePromptCommandKind>()
        //     .Except(comboArray.Select(x => x.Command.CommandKind))
        //     .ToArray();
        // if (unmappedCommands.Length > 0)
        //     throw new ArgumentException("The following commands are not mapped: " + string.Join(", ", unmappedCommands), nameof(combos));
        _keyMaps = keyMapArray;
        _statuses = _keyMaps
            .Select(x => x.Command.Status)
            .Distinct(ReferenceEqualityComparer<ICommandStatus>.Instance)
            .ToArray();
    }

    /// <summary>
    /// Run will start an interactive prompt
    /// </summary>
    public string Run()
    {
        StartStatuses();

        var mainStatus = GetStatus<BasicStatus>();
        ICommand? command;
        do
        {
            command = ReadKeyCombo(mainStatus);
            command?.Run();
            Debug.WriteLineIf(command is not null, $"Command finished! InputPosition: {mainStatus.InputPosition} Cursor: {Console.GetCursorPosition()}");
            mainStatus.LastCommand = command ?? mainStatus.LastCommand;
        } while (command is not ExecuteCommand);

        string output = ((ExecuteCommand)command).GetCommand();

        NotifySendToStatuses(output);
        return output;
    }
    private ICommand? ReadKeyCombo(BasicStatus mainStatus)
    {
        var candidates = _keyMaps;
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
                Debug.WriteLine($"CMD FOUND: {command}");
                return command;
            }

            if (candidates.Length == 0)
            {
                if (index == 0 && key.KeyChar != 0)
                {
                    var command = new InsertCharacterCommand(mainStatus, key.KeyChar);
                    Debug.WriteLine($"CMD NOT FOUND: {command}");
                    return command;
                }

                Debug.WriteLine("NOT FOUND, NOOP");
                return null;
            }
            Debug.WriteLine("STILL CANDIDATES, READING NEXT KEY");
            index++;
        }
    }

    private void StartStatuses()
    {
        foreach (var commandStatus in _statuses)
        {
            commandStatus.Start();
        }
    }

    private void NotifySendToStatuses(string output)
    {
        foreach (var commandStatus in _statuses)
        {
            commandStatus.Reset(output);
        }
    }

    private TStatus GetStatus<TStatus>() where TStatus : ICommandStatus
    {
        return _statuses.OfType<TStatus>().Single();
    }

    private sealed class ReferenceEqualityComparer<T> : IEqualityComparer<T> where T : class
    {
        public static IEqualityComparer<T> Instance { get; } = new ReferenceEqualityComparer<T>();
        public bool Equals(T? x, T? y) => ReferenceEquals(x, y);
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