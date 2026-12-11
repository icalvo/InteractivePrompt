using System.Text.RegularExpressions;

namespace Icm.Commands;

public abstract class AutocompleteCommandBase(BasicStatus mainStatus, AutocompleteStatus status) : CommandBase
{
    protected void RunAutocomplete(bool isForwardDirection)
    {
        var completionList = status.Completions?.ToList();
        if (completionList is not { Count: > 0 }) return;
        var tempPosition = mainStatus.InputPosition;
        var word = new List<char>();
        while (tempPosition-- > 0 && !string.IsNullOrWhiteSpace(mainStatus.Input[tempPosition].ToString()))
            word.Insert(0, mainStatus.Input[tempPosition]);
        var lastCommandWasAutocomplete = mainStatus.LastCommand is AutocompleteCommandBase;

        if (lastCommandWasAutocomplete)
        {
            if (status.WordIterator is not { } existingIterator)
            {
                return;
            }

            existingIterator.MoveNext();
            mainStatus.ClearLine();
            if (status.Completion is { } previousCompletion)
            {
                for (var i = 0; i < previousCompletion.Length; i++)
                {
                    mainStatus.Input.RemoveAt(--mainStatus.InputPosition);
                }
            }
            else
            {
                for (var i = 0; i < string.Concat(word).Length; i++)
                {
                    mainStatus.Input.RemoveAt(--mainStatus.InputPosition);
                }
            }

            mainStatus.RewriteLine();
        }
        else
        {
            mainStatus.ClearLine();
            for (var i = 0; i < string.Concat(word).Length; i++)
            {
                mainStatus.Input.RemoveAt(--mainStatus.InputPosition);
            }

            mainStatus.RewriteLine();
            status.WordIterator = GetMatch(completionList, string.Concat(word), isForwardDirection).GetEnumerator();
            while (status.WordIterator.Current is null)
            {
                status.WordIterator.MoveNext();
            }
        }

        if (status.WordIterator is not { } wordIterator || wordIterator.Current is not { } completion)
        {
            return;
        }

        status.Completion = completion;
        mainStatus.ClearLine();
        foreach (var c in completion)
        {
            mainStatus.Input.Insert(mainStatus.InputPosition++, c);
        }

        mainStatus.RewriteLine();
    }
    
    private static IEnumerable<string> GetMatch(List<string> s, string input, bool isForwardDirection)
    {
        s.Add(input);
        for (var i = -1; i < s.Count; )
        {
            var direction = isForwardDirection ? 1 : -1;
            i = BasicStatus.PositiveModulo(i + direction, s.Count);

            if (Regex.IsMatch(s[i], ".*(?:" + Regex.Escape(input) + ").*", RegexOptions.IgnoreCase))
            {
                yield return s[i];
            }
        }
    }

    public override ICommandStatus Status => status;
}