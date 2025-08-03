namespace Icm.Commands;

public class InsertCharacterCommand : CommandBase
{
    public InsertCharacterCommand(char character)
    {
        Character = character;
    }

    public char Character { get; }
    public override void Run(InteractivePromptStatus status)
    {
        status.Input.Insert(status.InputPosition++, Character);
        status.RewriteLine();
    }
}