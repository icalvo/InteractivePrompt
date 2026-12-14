namespace Icm.Commands;

public class ReturnCommand(BasicStatus mainStatus, string? fixedResult = null) : CommandBase
{
    public override void Run()
    {
    }

    public override ICommandStatus Status => mainStatus;

    public string GetResult()
    {
        if (fixedResult != null)
        {
            return fixedResult;
        }
        else
        {
            mainStatus.IncrementPositionTo(mainStatus.Input.Count);
            Console.WriteLine();

            return string.Concat(mainStatus.Input);
        }
    }

    [Obsolete("Use GetResult() instead.")]
    public string GetCommand() => GetResult();

    public override string ToString() => $"Return {fixedResult ?? "<INPUT_LINE>"}";
}
