using System.Collections;

namespace Icm.Commands;

public class InputList : IEnumerable<char>
{
    private readonly List<char> _charList;

    private InputList(string text)
    {
        _charList = [.. text];
    }

    public InputList()
    {
        _charList = [];
    }

    public static implicit operator InputList(string text) => new(text);

    public IEnumerator<char> GetEnumerator() => _charList.GetEnumerator();

    public int Count => _charList.Count;

    public void Insert(int index, char item)
    {
        _charList.Insert(index, item);
    }

    public void RemoveAt(int index)
    {
        _charList.RemoveAt(index);
    }

    public char this[int index] => _charList[index];

    IEnumerator IEnumerable.GetEnumerator() => ((IEnumerable)_charList).GetEnumerator();

    public override string ToString() => new([.. _charList]);
}
