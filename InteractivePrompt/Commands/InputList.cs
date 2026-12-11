using System.Collections;

namespace Icm.Commands;

public class InputList : IEnumerable<char>
{
    private readonly List<char> _charList;

    private InputList(string text)
    {
        _charList = [.. text];
        NewLineCount = _charList.Count(c => c == '\n');
    }

    public InputList()
    {
        _charList = [];
    }

    public int NewLineCount { get; private set; }

    public static implicit operator InputList(string text) => new(text);

    public IEnumerator<char> GetEnumerator() => _charList.GetEnumerator();

    public int Count => _charList.Count;

    public void Insert(int index, char item)
    {
        _charList.Insert(index, item);
        NewLineCount += item == '\n' ? 1 : 0;
    }

    public void RemoveAt(int index)
    {
        var item = _charList[index];
        _charList.RemoveAt(index);
        NewLineCount -= item == '\n' ? 1 : 0;
    }

    public char this[int index] => _charList[index];

    public List<char> this[Range index] => _charList[index];

    IEnumerator IEnumerable.GetEnumerator() => ((IEnumerable)_charList).GetEnumerator();

    public override string ToString() => new([.. _charList]);
}
