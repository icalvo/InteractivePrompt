namespace Icm.Commands;

public class InsertCharacterCommand(BasicStatus mainStatus, char character) : CommandBase
{
    public char Character { get; } = character;

    public override void Run()
    {
        mainStatus.Input.Insert(mainStatus.InputPosition++, Character);
        
        // Console.Write(string.Concat(Character));
        mainStatus.RewriteLine();
    }

    public override ICommandStatus Status => mainStatus;
    public override string ToString()
    {
        var charRep = Character == '\n' ? @"\n" : Character.ToString();
        return $"{base.ToString()} {charRep}";
    }
}