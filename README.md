# InteractivePrompt

Small building blocks for console REPLs: line editing, command history, and tab completion. You provide the prompt and the eval.

## Features

- Word completion via Tab (you supply the completion list)
- Command history (up / down arrows)
- Shell-style navigation (left/right, Home/End, Esc, and related shortcuts)
- Cross-platform console I/O

## Installation

```bash
dotnet add package Ic.InteractivePrompt
```

Or browse [NuGet](https://www.nuget.org/packages/Ic.InteractivePrompt/).

## Example

See `Example/Program.cs` for a runnable demo. Sketch:

```csharp
using Icm;
using Icm.Commands;

var status = new BasicStatus { Prompt = "cool> " };
var autocomplete = new AutocompleteStatus
{
    Completions = ["contracts", "contractearnings", "cancels"],
};
var history = new HistoryStatus();

KeyMap[] keyMaps =
[
    ..BasicStatus.DefaultKeyMap(status),
    ..HistoryStatus.DefaultKeyMap(status, history),
    ..AutocompleteStatus.DefaultKeyMap(autocomplete, status),
];

var prompt = new InteractivePrompt(keyMaps);
while (true)
{
    var line = prompt.Run();
    Console.WriteLine($"You typed: {line}");
}
```

## License

MIT
