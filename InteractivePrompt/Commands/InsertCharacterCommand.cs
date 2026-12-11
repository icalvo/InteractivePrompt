namespace Icm.Commands;

public class InsertCharacterCommand(BasicStatus mainStatus, char character) : CommandBase
{
    public char Character { get; } = character;

    public override void Run()
    {
        mainStatus.Input.Insert(mainStatus.InputPosition++, Character);
        mainStatus.RewriteLine();
    }

    public override ICommandStatus Status => mainStatus;
    public override string ToString() => $"{nameof(InsertCharacterCommand)} {Utils.EscapeChar(Character)}";
}
