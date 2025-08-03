using Icm;

Console.WriteLine("InteractivePrompt Demo");
const string quitCommand = "quit";
var ip = new InteractivePrompt(ComboParser.Default(quitCommand));
while (true)
{
    var cmd = ip.Run("EXAMPLE> ");
    if (cmd == quitCommand)
        Environment.Exit(0);
    Console.WriteLine($"Last command was: {cmd}");
}