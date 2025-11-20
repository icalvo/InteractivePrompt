using Icm;
using Icm.Commands;

Console.WriteLine("InteractivePrompt Demo");
const string quitCommand = "quit";
var b = new BasicStatus();
var ac = new AutocompleteStatus();
var h = new HistoryStatus();
KeyMap[] keyMaps = [
    ..BasicStatus.DefaultKeyMap(b),
    new(ConsoleKey.Escape, new ExecuteCommand(b, quitCommand)),
    ..HistoryStatus.DefaultKeyMap(b, h),
    ..AutocompleteStatus.DefaultKeyMap(ac, b)
];
foreach (var keyMap in keyMaps)
{
    Console.WriteLine(keyMap);
}
var ip = new InteractivePrompt(keyMaps);
while (true)
{
    b.Prompt = "EXAMPLE> ";
    ac.Completions = ["foo", "bar", "baz"];
    var cmd = ip.Run();
    if (cmd == quitCommand)
        Environment.Exit(0);
    Console.WriteLine($"Last command was: {cmd}");
}