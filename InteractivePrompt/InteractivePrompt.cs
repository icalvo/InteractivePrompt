using Icm.Commands;

namespace Icm;

/// <summary>
/// Adapted from:  
/// </summary>
public class InteractivePrompt
{
    private readonly ComboParser _parser;

    public InteractivePrompt(ComboParser parser)
    {
        _parser = parser;
    }
    
    private readonly InteractivePromptStatus _status = new();
    /// <summary>
    /// Run will start an interactive prompt
    /// </summary>
    /// <param name="prompt">The prompt for the interactive shell</param>
    /// <param name="completions">Completion list</param>
    public string Run(string prompt, IEnumerable<string>? completions = null)
    {
        _status.Prompt = prompt;
        _status.Input = [];
        _status.StartingCursorLeft = prompt.Length;
        _status.StartingCursorTop = Console.CursorTop;
        _status.InputPosition = 0;

        Console.Write(prompt);
        ICommand? command;
        do
        {
            command = _parser.ReadCombo();
            command?.Run(_status);
                    
            _status.LastCommand = command ?? _status.LastCommand;
        } while (command is not SendCommand);

        string cmd = ((SendCommand)command).GetCommand(_status);

        _parser.NotifySendToStatuses(cmd);
        return cmd;
    }
}
