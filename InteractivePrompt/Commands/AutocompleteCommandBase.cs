using System.Diagnostics;
using System.Text.RegularExpressions;

namespace Icm.Commands;

public abstract class AutocompleteCommandBase : CommandBase 
{
    private readonly AutocompleteStatus _status;

    public AutocompleteCommandBase(AutocompleteStatus status)
    {
        _status = status;
    }
    protected void RunAutocomplete(InteractivePromptStatus status, bool isForwardDirection)
    {
        var completionList = _status.Completions?.ToList();
        if (completionList is not { Count: > 0 }) return;
        var tempPosition = status.InputPosition;
        var word = new List<char>();
        while (tempPosition-- > 0 && !string.IsNullOrWhiteSpace(status.Input[tempPosition].ToString()))
            word.Insert(0, status.Input[tempPosition]);
        var lastCommandWasAutocomplete = status.LastCommand is AutocompleteCommandBase;

        if (lastCommandWasAutocomplete)
        {
            Debug.Assert(_status.WordIterator != null, nameof(_status.WordIterator) + " != null");
            _status.WordIterator.MoveNext();
            status.ClearLine();
            if (_status.Completion != null)
            {
                for (var i = 0; i < _status.Completion.Length; i++)
                {
                    status.Input.RemoveAt(--status.InputPosition);
                }
            }
            else
            {
                for (var i = 0; i < string.Concat(word).Length; i++)
                {
                    status.Input.RemoveAt(--status.InputPosition);
                }
            }

            status.RewriteLine();
        }
        else
        {
            status.ClearLine();
            for (var i = 0; i < string.Concat(word).Length; i++)
            {
                status.Input.RemoveAt(--status.InputPosition);
            }

            status.RewriteLine();
            _status.WordIterator = GetMatch(completionList, string.Concat(word), isForwardDirection).GetEnumerator();
            while (_status.WordIterator.Current == null)
                _status.WordIterator.MoveNext();
        }

        _status.Completion = _status.WordIterator.Current;
        status.ClearLine();
        foreach (var c in _status.Completion.ToCharArray())
        {
            status.Input.Insert(status.InputPosition++, c);
        }

        status.RewriteLine();
    }
    
    private static IEnumerable<string> GetMatch(List<string> s, string input, bool isForwardDirection)
    {
        s.Add(input);
        for (var i = -1; i < s.Count; )
        {
            var direction = isForwardDirection ? 1 : -1;
            i = InteractivePromptStatus.PositiveModulo(i + direction, s.Count);

            if (Regex.IsMatch(s[i], ".*(?:" + Regex.Escape(input) + ").*", RegexOptions.IgnoreCase))
            {
                yield return s[i];
            }
        }
    }
}