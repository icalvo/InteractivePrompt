namespace Icm.Commands;

public class InteractivePromptStatus
{
    public string Prompt;
    public int InputPosition;
    public List<char> Input;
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
                if (currentLine == 0)
                {
                    currentPos += Prompt.Length;
                }
                break;
            }
            currentPos++;
        }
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

    public int GetCurrentLineForInput()
    {
        var currentLine = 0;
        for (var i = 0; i < Input.Count; i++)
        {
            if (Input[i] == '\n')
                currentLine += 1;
            if (i == InputPosition)
                break;
        }
        return currentLine;
    }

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
}