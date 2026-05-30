using System.Diagnostics;
using static System.ConsoleKey;
using static System.ConsoleModifiers;

namespace Icm.Commands;

public class BasicStatus : ICommandStatus
{
    public string Prompt = string.Empty;
    public int InputPosition;
    public InputList Input = new();
    public int StartingCursorLeft;
    public int StartingCursorTop;
    public ICommand? LastCommand;

    /// <summary>
    /// Gets the cursor position relative to the current line it is on
    /// </summary>
    public (int pos, int line) GetCursorRelativePosition()
    {
        var currentPos = 0;
        var currentLine = 0;
        for (var i = 0; i < Input.Count; i++)
        {
            if (Input[i] == '\n')
            {
                currentLine += 1;
                currentPos = 0;
            }
            if (i == InputPosition)
            {
                break;
            }
            currentPos++;
        }
        
        if (currentLine == 0)
        {
            currentPos += Prompt.Length;
        }
        Debug.Print($"Cursor relative position: {currentPos}, {currentLine}");
        return (currentPos, currentLine);
    }

    /// <summary>
    /// A hacktastic way to scroll the buffer - WriteLine
    /// </summary>
    /// <param name="lines"></param>
    private void ScrollBuffer(int lines = 0)
    {
        for (var i = 0; i <= lines; i++)
            Console.WriteLine("");
        Console.SetCursorPosition(0, Console.CursorTop - lines);
        StartingCursorTop = Console.CursorTop - lines;
    }

    public int GetCurrentLineForInput() => Input[..InputPosition].Count(a => a == '\n');

    /// <summary>
    /// RewriteLine will rewrite every character in the input List, and given the inputPosition
    /// will determine whether to continue to the next line
    /// </summary>
    public void RewriteLine()
    {
        try
        {
            Console.SetCursorPosition(StartingCursorLeft, StartingCursorTop);
            var (pos, line) = GetCursorRelativePosition();
            var cursorTop = StartingCursorTop;
            int cursorLeft;

            if (GetCurrentLineForInput() == 0)
            {
                cursorTop += (InputPosition + Prompt.Length) / Console.BufferWidth;
                cursorLeft = InputPosition + Prompt.Length;
            }
            else
            {
                cursorTop += line;
                cursorLeft = pos - 1;
            }

            // if the new vertical cursor position is going to exceed the buffer height (i.e., we are
            // at the bottom of console) then we need to scroll the buffer however much we are about to exceed by
            if (cursorTop >= Console.BufferHeight)
            {
                ScrollBuffer(cursorTop - Console.BufferHeight + 1);
                RewriteLine();
                return;
            }

            Console.Write(string.Concat(Input));
            Console.SetCursorPosition(PositiveModulo(cursorLeft, Console.BufferWidth), cursorTop);
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }
    }

    private bool InputIsOnNewLine()
    {
        return InputPosition + Prompt.Length > Console.BufferWidth - 1;
    }

    public static int PositiveModulo(int x, int m)
    {
        return (x % m + m) % m;
    }

    public void ClearLine()
    {
        var cursorLeft = InputIsOnNewLine() ? 0 : this.Prompt.Length;
        Console.SetCursorPosition(cursorLeft, Console.CursorTop);
        Console.Write(new string(' ', this.Input.Count + 5));
    }

    public int GetNewlines() =>
        Input.Count(a => a == '\n') > Input.Count / Console.BufferWidth
            ? Input.Count(a => a == '\n')
            : Input.Count / Console.BufferWidth;

    public void IncrementPositionTo(int pos)
    {
        IncrementPositionBy(pos - InputPosition);
    }
    public void IncrementPositionBy(int increment)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(increment);
        if (InputPosition >= Input.Count)
        {
            Debug.Print("Already at the end of the line");
            return;
        }

        InputPosition += increment;
        var (cursorLeftPosition, _) = GetCursorRelativePosition();
        var cursorTopPosition = Console.CursorTop;
        if (Console.CursorLeft + 1 >= Console.BufferWidth 
            || Input[InputPosition-1] == '\n')
        {
            Debug.Print("Jumping to the next line");
            cursorLeftPosition = 0;
            cursorTopPosition = Console.CursorTop + 1;
        }

        var left = cursorLeftPosition % Console.BufferWidth;
        var top = cursorTopPosition;
        Console.SetCursorPosition(left, top);
    }

    public void DecrementPositionTo(int pos) => DecrementPositionBy(InputPosition - pos);

    public void DecrementPositionBy(int dec)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(dec);
        if (InputPosition <= 0)
        {
            Debug.Print("Already at the beginning of the line");
            return;
        }

        InputPosition -= dec;
        if (InputPosition == 0)
        {
            Console.SetCursorPosition(Prompt.Length, StartingCursorTop);
            return;
        }
        
        var (cursorLeftPosition, _) = GetCursorRelativePosition();
        var cursorTopPosition = Console.CursorTop;
        if (GetCurrentLineForInput() == 0)
            cursorLeftPosition %= Console.BufferWidth;

        if (Console.CursorLeft == 0)
            cursorTopPosition = Console.CursorTop - 1;

        Console.SetCursorPosition(cursorLeftPosition, cursorTopPosition);
    }

    public void Start()
    {
        Console.Write(Prompt);
        Input = [];
        StartingCursorLeft = Prompt.Length;
        StartingCursorTop = Console.CursorTop;
        InputPosition = 0;
    }

    public void Reset(string output)
    {
    }

    public static KeyMap[] DefaultKeyMap(BasicStatus ms)
    {
        return 
        [ 
            new KeyMap(LeftArrow, new CursorLeftCommand(ms)),
            new KeyMap(Control, H, new CursorLeftCommand(ms)),
            new KeyMap(RightArrow, new CursorRightCommand(ms)),
            new KeyMap(Control, L, new CursorRightCommand(ms)),
            new KeyMap(Home, new MoveCursorToStartCommand(ms)),
            new KeyMap(Control, S, new MoveCursorToStartCommand(ms)),
            new KeyMap(End, new MoveCursorToEndCommand(ms)),
            new KeyMap(Control, E, new MoveCursorToEndCommand(ms)),
            new KeyMap(Delete, new DeleteCharToTheRightCommand(ms)),
            new KeyMap(Backspace, new DeleteCharToTheLeftCommand(ms)),
            new KeyMap(new ExecuteCommand(ms), new FuncKeyCondition("Enter when no more keys queued", key => key is { Key: Enter, Modifiers: ConsoleModifiers.None } && !Console.KeyAvailable)),
            new KeyMap(Shift, Enter, new InsertCharacterCommand(ms, '\n'))
        ];
    }
}