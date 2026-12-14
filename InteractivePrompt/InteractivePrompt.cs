using System.Diagnostics;
using Icm.Commands;

namespace Icm;

public class InteractivePrompt
{
    private readonly KeyMap[] _keyMaps;
    private readonly ICommandStatus[] _statuses;

    public InteractivePrompt(params IEnumerable<KeyMap> keyMaps)
    {
        _keyMaps = [.. keyMaps];
        _statuses = [.. _keyMaps
            .Select(x => x.Command.Status)
            .Distinct(ReferenceEqualityComparer<ICommandStatus>.Instance)];
    }

    /// <summary>
    /// Starts an interactive line editor and returns the submitted string.
    /// </summary>
    public string ReadLine()
    {
        StartStatuses();

        var mainStatus = GetStatus<BasicStatus>();
        ICommand? command;
        do
        {
            command = ReadKeyCombo(mainStatus);
            if (command is not null)
            {
                Console.CursorVisible = false;
                try
                {
                    command.Run();
                }
                finally
                {
                    Console.CursorVisible = true;
                }
            }

            Debug.WriteLineIf(command is not null, $"Command finished! InputPosition: {mainStatus.InputPosition} Cursor: {Console.GetCursorPosition()} RelPos: {mainStatus.GetCursorRelativePosition()}");
            mainStatus.LastCommand = command ?? mainStatus.LastCommand;
        } while (command is not ReturnCommand);

        string output = ((ReturnCommand)command).GetResult();

        NotifySendToStatuses(output);
        return output;
    }

    [Obsolete("Use ReadLine() instead.")]
    public string Run() => ReadLine();

    private ICommand? ReadKeyCombo(BasicStatus mainStatus)
    {
        var candidates = _keyMaps;
        var index = 0;
        while (true)
        {
            var key = ReadKeyHandlingResize(mainStatus);
            var mod = key.Modifiers == ConsoleModifiers.None ? "" : key.Modifiers + " ";
            Debug.WriteLine($"READ KEY: {mod}{key.Key}");
            candidates = [.. candidates.Where(c => c.KeyConditions.ElementAtOrDefault(index)?.IsMatch(key) ?? false)];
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

    private static ConsoleKeyInfo ReadKeyHandlingResize(BasicStatus mainStatus)
    {
        if (Console.IsInputRedirected)
        {
            return Console.ReadKey(true);
        }

        var lastSize = GetConsoleSize();
        while (!Console.KeyAvailable)
        {
            var currentSize = GetConsoleSize();
            if (currentSize != lastSize)
            {
                lastSize = currentSize;
                RedrawOnResize(mainStatus);
            }

            Thread.Sleep(25);
        }

        if (GetConsoleSize() != lastSize)
        {
            RedrawOnResize(mainStatus);
        }

        return Console.ReadKey(true);
    }

    private static (int BufferWidth, int BufferHeight) GetConsoleSize() =>
        (Console.BufferWidth, Console.BufferHeight);

    private static void RedrawOnResize(BasicStatus mainStatus)
    {
        Console.CursorVisible = false;
        try
        {
            mainStatus.RedrawAll();
        }
        finally
        {
            Console.CursorVisible = true;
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

    private TStatus GetStatus<TStatus>()
        where TStatus : ICommandStatus
    {
        return _statuses.OfType<TStatus>().Single();
    }
}
