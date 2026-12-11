using System.Diagnostics;
using System.Text;
using static System.ConsoleKey;
using static System.ConsoleModifiers;

namespace Icm.Commands;

public class BasicStatus : ICommandStatus
{
    private readonly List<(int StartCol, int Length)> _renderedRows = [];
    private int _promptStartLeft;

    public string Prompt { get; set; } = string.Empty;

    public int InputPosition { get; set; }

    public InputList Input { get; set; } = new();

    public int StartingCursorLeft { get; set; }

    public int StartingCursorTop { get; set; }

    public ICommand? LastCommand { get; set; }

    public void Start()
    {
        Console.CursorVisible = true;
        _promptStartLeft = Console.CursorLeft;
        Console.Write(Prompt);
        Input = [];
        StartingCursorLeft = Console.CursorLeft;
        StartingCursorTop = Console.CursorTop;
        InputPosition = 0;
        _renderedRows.Clear();
        _renderedRows.Add((StartingCursorLeft, 0));
    }

    /// <summary>
    /// Gets the cursor position (column, row offset from <see cref="StartingCursorTop"/>)
    /// for the current <see cref="InputPosition"/>, accounting for newlines and console wrapping.
    /// </summary>
    public (int pos, int line) GetCursorRelativePosition() => GetCursorRelativePosition(InputPosition);

    private (int Col, int Row) GetCursorRelativePosition(int index)
    {
        var width = Math.Max(1, Console.BufferWidth);
        var col = StartingCursorLeft;
        var row = 0;
        var limit = Math.Clamp(index, 0, Input.Count);

        for (var i = 0; i < limit; i++)
        {
            if (Input[i] == '\n')
            {
                row++;
                col = 0;
            }
            else
            {
                col++;
                if (col >= width)
                {
                    col = 0;
                    row++;
                }
            }
        }

        Debug.Print($"Cursor relative position: {col}, {row}");
        return (col, row);
    }

    private List<(int StartCol, string Text)> BuildVisualRows(int width)
    {
        var rows = new List<(int StartCol, string Text)>();
        var startCol = StartingCursorLeft;
        var current = new StringBuilder();

        foreach (var c in Input)
        {
            if (c == '\n')
            {
                rows.Add((startCol, current.ToString()));
                current.Clear();
                startCol = 0;
            }
            else
            {
                current.Append(c);
                if (startCol + current.Length >= width)
                {
                    rows.Add((startCol, current.ToString()));
                    current.Clear();
                    startCol = 0;
                }
            }
        }

        rows.Add((startCol, current.ToString()));
        return rows;
    }

    /// <summary>
    /// Scrolls the console buffer down by the given number of lines and updates <see cref="StartingCursorTop"/>.
    /// </summary>
    /// <param name="lines">Number of lines to scroll.</param>
    private void ScrollBuffer(int lines)
    {
        if (lines <= 0)
        {
            return;
        }

        Console.SetCursorPosition(0, Console.BufferHeight - 1);
        for (var i = 0; i < lines; i++)
        {
            Console.WriteLine();
        }

        StartingCursorTop = Math.Max(0, StartingCursorTop - lines);
    }

    public int GetCurrentLineForInput() => Input[..InputPosition].Count(a => a == '\n');

    /// <summary>
    /// RewriteLine will rewrite every character in the input List, clear any leftover characters
    /// from previous renders, and place the cursor at <see cref="InputPosition"/>.
    /// </summary>
    public void RewriteLine()
    {
        try
        {
            var width = Math.Max(1, Console.BufferWidth);
            var rows = BuildVisualRows(width);

            // If the rendered input would exceed the buffer height, scroll first so all rows fit.
            var overflow = StartingCursorTop + rows.Count - Console.BufferHeight;
            if (overflow > 0)
            {
                ScrollBuffer(overflow);
            }

            // Write each logical line (split only on '\n') in a single Console.Write so the
            // terminal preserves soft-wrap metadata across wrapped rows for clean resize reflow.
            var logicalLines = Input.ToString().Split('\n');
            var currentRowOffset = 0;
            for (var i = 0; i < logicalLines.Length; i++)
            {
                var lineStartCol = i == 0 ? StartingCursorLeft : 0;
                var lineTop = StartingCursorTop + currentRowOffset;
                if (lineTop >= Console.BufferHeight)
                {
                    break;
                }

                var clampedStart = Math.Clamp(lineStartCol, 0, width - 1);
                Console.SetCursorPosition(clampedStart, lineTop);
                Console.Write(logicalLines[i]);

                var lineRowSpan = (clampedStart + logicalLines[i].Length) / width + 1;
                var lastRowIndex = currentRowOffset + lineRowSpan - 1;
                var lastRowTop = StartingCursorTop + lastRowIndex;
                if (lastRowIndex < _renderedRows.Count && lastRowTop < Console.BufferHeight)
                {
                    var (prevStartCol, prevLength) = _renderedRows[lastRowIndex];
                    var prevEndCol = Math.Min(prevStartCol + prevLength, width);
                    var newEndCol = (clampedStart + logicalLines[i].Length) % width;
                    if (prevEndCol > newEndCol)
                    {
                        Console.SetCursorPosition(newEndCol, lastRowTop);
                        var maxCols = lastRowTop == Console.BufferHeight - 1 ? width - 1 : width;
                        var clearEnd = Math.Min(prevEndCol, maxCols);
                        if (clearEnd > newEndCol)
                        {
                            Console.Write(new string(' ', clearEnd - newEndCol));
                        }
                    }
                }

                currentRowOffset += lineRowSpan;
            }

            // Clear any extra rows left over from a taller previous render.
            for (var r = rows.Count; r < _renderedRows.Count; r++)
            {
                var rowTop = StartingCursorTop + r;
                if (rowTop >= Console.BufferHeight)
                {
                    break;
                }

                var (prevStartCol, prevLength) = _renderedRows[r];
                if (prevLength <= 0)
                {
                    continue;
                }

                var clampedStart = Math.Clamp(prevStartCol, 0, width - 1);
                var maxCols = rowTop == Console.BufferHeight - 1 ? width - 1 : width;
                var clearLength = Math.Min(prevLength, Math.Max(0, maxCols - clampedStart));
                if (clearLength > 0)
                {
                    Console.SetCursorPosition(clampedStart, rowTop);
                    Console.Write(new string(' ', clearLength));
                }
            }

            _renderedRows.Clear();
            foreach (var (startCol, text) in rows)
            {
                _renderedRows.Add((startCol, text.Length));
            }

            SetCursorToInputPosition();
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }
    }

    public void RedrawAll()
    {
        try
        {
            var width = Math.Max(1, Console.BufferWidth);
            var height = Math.Max(1, Console.BufferHeight);

            var (rowsAboveCursor, totalReflowedRows) = GetReflowedRowMetrics(width);
            var newPromptTop = Math.Clamp(Console.CursorTop - rowsAboveCursor, 0, height - 1);

            for (var r = 0; r < totalReflowedRows; r++)
            {
                var rowTop = newPromptTop + r;
                if (rowTop >= height)
                {
                    break;
                }

                var startCol = r == 0 ? Math.Clamp(_promptStartLeft, 0, width - 1) : 0;
                var maxCols = rowTop == height - 1 ? width - 1 : width;
                var clearLength = Math.Max(0, maxCols - startCol);
                if (clearLength > 0)
                {
                    Console.SetCursorPosition(startCol, rowTop);
                    Console.Write(new string(' ', clearLength));
                }
            }

            Console.SetCursorPosition(Math.Clamp(_promptStartLeft, 0, width - 1), newPromptTop);
            Console.Write(Prompt);
            StartingCursorLeft = Console.CursorLeft;
            StartingCursorTop = Console.CursorTop;
            _renderedRows.Clear();
            RewriteLine();
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }
    }

    private (int RowsAboveCursor, int TotalRows) GetReflowedRowMetrics(int width)
    {
        var fullText = Prompt + Input;
        var fullCursorIndex = Prompt.Length + Math.Clamp(InputPosition, 0, Input.Count);
        var logicalLines = fullText.Split('\n');

        var totalRows = 0;
        var rowsAboveCursor = 0;
        var charIndex = 0;
        var foundCursor = false;

        for (var i = 0; i < logicalLines.Length; i++)
        {
            var line = logicalLines[i];
            var startOffset = i == 0 ? _promptStartLeft : 0;
            var cells = startOffset + line.Length;
            var lineRows = cells == 0 ? 1 : (cells + width - 1) / width;

            if (!foundCursor && fullCursorIndex <= charIndex + line.Length)
            {
                var offsetInLine = fullCursorIndex - charIndex;
                var cursorCells = startOffset + offsetInLine;
                var cursorRowInLine = cursorCells == 0
                    ? 0
                    : offsetInLine == line.Length && cursorCells % width == 0
                        ? (cursorCells - 1) / width
                        : cursorCells / width;
                rowsAboveCursor = totalRows + cursorRowInLine;
                foundCursor = true;
            }

            totalRows += lineRows;
            charIndex += line.Length + 1;
        }

        return (rowsAboveCursor, Math.Max(1, totalRows));
    }

    public static int PositiveModulo(int x, int m) => ((x % m) + m) % m;

    public void ClearLine()
    {
        var width = Math.Max(1, Console.BufferWidth);
        for (var r = 0; r < _renderedRows.Count; r++)
        {
            var rowTop = StartingCursorTop + r;
            if (rowTop >= Console.BufferHeight)
            {
                break;
            }

            var (startCol, length) = _renderedRows[r];
            if (length <= 0)
            {
                continue;
            }

            var clampedStart = Math.Clamp(startCol, 0, width - 1);
            var clearLength = Math.Min(length, width - clampedStart);
            Console.SetCursorPosition(clampedStart, rowTop);
            Console.Write(new string(' ', clearLength));
        }

        _renderedRows.Clear();
        Console.SetCursorPosition(
            Math.Clamp(StartingCursorLeft, 0, width - 1),
            Math.Clamp(StartingCursorTop, 0, Math.Max(0, Console.BufferHeight - 1)));
    }

    public int GetNewlines() => BuildVisualRows(Math.Max(1, Console.BufferWidth)).Count - 1;

    public void IncrementPositionTo(int pos)
    {
        if (pos <= InputPosition)
        {
            return;
        }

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

        InputPosition = Math.Min(Input.Count, InputPosition + increment);
        SetCursorToInputPosition();
    }

    public void DecrementPositionTo(int pos)
    {
        if (pos >= InputPosition)
        {
            return;
        }

        DecrementPositionBy(InputPosition - pos);
    }

    public void DecrementPositionBy(int dec)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(dec);
        if (InputPosition <= 0)
        {
            Debug.Print("Already at the beginning of the line");
            return;
        }

        InputPosition = Math.Max(0, InputPosition - dec);
        SetCursorToInputPosition();
    }

    private void SetCursorToInputPosition()
    {
        var (col, row) = GetCursorRelativePosition(InputPosition);
        var left = Math.Clamp(col, 0, Math.Max(0, Console.BufferWidth - 1));
        var top = Math.Clamp(StartingCursorTop + row, 0, Math.Max(0, Console.BufferHeight - 1));
        Console.SetCursorPosition(left, top);
    }

    public void Reset(string output)
    {
    }

    public static KeyMap[] DefaultKeyMap(BasicStatus ms) => [
            new(LeftArrow, new CursorLeftCommand(ms)),
            new(Control, H, new CursorLeftCommand(ms)),
            new(RightArrow, new CursorRightCommand(ms)),
            new(Control, L, new CursorRightCommand(ms)),
            new(Home, new MoveCursorToStartCommand(ms)),
            new(Control, S, new MoveCursorToStartCommand(ms)),
            new(End, new MoveCursorToEndCommand(ms)),
            new(Control, E, new MoveCursorToEndCommand(ms)),
            new(Delete, new DeleteCharToTheRightCommand(ms)),
            new(Backspace, new DeleteCharToTheLeftCommand(ms)),
            new(
                new FuncKeyCondition("Enter when no more keys queued", key => key is { Key: Enter, Modifiers: ConsoleModifiers.None } && !Console.KeyAvailable),
                new ExecuteCommand(ms)),
            new(
                new FuncKeyCondition("Enter when more keys queued (paste)", key => key is { Key: Enter, Modifiers: ConsoleModifiers.None } && Console.KeyAvailable),
                new InsertCharacterCommand(ms, '\n')),
            new(Shift, Enter, new InsertCharacterCommand(ms, '\n'))
        ];
}
