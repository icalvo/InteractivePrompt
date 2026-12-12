# InteractivePrompt

[![NuGet](https://img.shields.io/nuget/vpre/Ic.InteractivePrompt.svg)](https://www.nuget.org/packages/Ic.InteractivePrompt/)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)

A lightweight, extensible .NET framework for building interactive console prompts and line editors inside your own applications.

Instead of hardcoding a single REPL, `InteractivePrompt` decomposes a line editor into composable **statuses**, **commands**, and **key maps**. Use the built-in editing, history, and autocomplete modules out of the box—or plug in your own key bindings, multi-key chords, commands, and stateful behaviors.

## Features

- **Composable line editor**: Assemble only the behaviors you need via `KeyMap` collections.
- **Multi-line & wrapped input**: Full support for multi-line editing (`Shift+Enter`, pasted newlines), soft-wrapped lines, and automatic redraw/reflow on terminal resize.
- **Built-in modules**:
  - **Basic editing** (`BasicStatus`): cursor navigation, insertion, deletion, single-line or multi-line modes.
  - **Command history** (`HistoryStatus`): cycle through previous inputs.
  - **Tab completion** (`AutocompleteStatus`): cycle through matching completions for the word at the cursor.
- **Flexible key matching**: Single keys, modifier combinations, predicate-based conditions (`FuncKeyCondition`), and multi-key chord sequences.
- **Extensible by design**: Implement `ICommand`, `ICommandStatus`, and `IKeyCondition` to add custom editor features.

## Requirements

- .NET 11 (`net11.0`)

## Installation

```bash
dotnet add package Ic.InteractivePrompt
```

Or browse the package on [NuGet](https://www.nuget.org/packages/Ic.InteractivePrompt/).

## Quick Start

```csharp
using Icm;
using Icm.Commands;

const string quitCommand = "quit";

var basic = new BasicStatus();
var history = new HistoryStatus();
var autocomplete = new AutocompleteStatus
{
    Completions = ["help", "history", "status", "quit"],
};

KeyMap[] keyMaps =
[
    ..BasicStatus.DefaultKeyMap(basic),
    ..HistoryStatus.DefaultKeyMap(basic, history),
    ..AutocompleteStatus.DefaultKeyMap(autocomplete, basic),
    new(ConsoleKey.Escape, new ExecuteCommand(basic, quitCommand)),
];

var prompt = new InteractivePrompt(keyMaps);

while (true)
{
    basic.Prompt = "app> ";
    var input = prompt.Run();

    if (input == quitCommand)
    {
        break;
    }

    Console.WriteLine($"You entered: {input}");
}
```

## Core Concepts

`InteractivePrompt` is built around four small abstractions:

| Type | Namespace | Role |
| --- | --- | --- |
| `InteractivePrompt` | `Icm` | Runs the read-key loop, matches key sequences to commands, and manages status lifecycle. |
| `KeyMap` | `Icm` | Binds one or more `IKeyCondition`s (a key or key chord) to an `ICommand`. |
| `ICommand` / `CommandBase` | `Icm.Commands` | An action executed when its `KeyMap` matches. Exposes the `ICommandStatus` it belongs to. |
| `ICommandStatus` | `Icm.Commands` | Holds state for a feature across keystrokes and prompt runs (`Start()` and `Reset(string output)`). |

### How `InteractivePrompt.Run()` Works

1. **Discovery**: On construction, `InteractivePrompt` collects all distinct `ICommandStatus` instances referenced by your `KeyMap`s. Exactly one `BasicStatus` must be present.
2. **Start**: At the beginning of `Run()`, `Start()` is called on every status (`BasicStatus` renders the `Prompt` and resets the input buffer).
3. **Key loop**: Keys are read while watching for terminal resizes:
   - Keys are matched incrementally against all `KeyMap`s.
   - If a single `KeyMap` matches completely, its `ICommand.Run()` is executed.
   - If no `KeyMap` matches on the first key and `key.KeyChar != 0`, an `InsertCharacterCommand` inserts the character into `BasicStatus.Input`.
4. **Submit**: When an `ExecuteCommand` runs, the loop ends, `Reset(output)` is called on every status (for example, `HistoryStatus` records the submitted line), and `Run()` returns the resulting string.

## Built-in Modules & Default Key Bindings

### `BasicStatus`

Manages the prompt string, input buffer (`Input`), cursor position (`InputPosition`), and console rendering (`RewriteLine()`, `RedrawAll()`).

- `BasicStatus.DefaultKeyMap(basic)` — enables multi-line editing.
- `BasicStatus.NoMultilineKeyMap(basic)` — single-line only (disables `Shift+Enter` and pasted newlines).

| Keys | Command | Behavior |
| --- | --- | --- |
| `LeftArrow`, `Ctrl+H` | `CursorLeftCommand` | Move cursor left |
| `RightArrow`, `Ctrl+L` | `CursorRightCommand` | Move cursor right |
| `Home`, `Ctrl+S` | `MoveCursorToStartCommand` | Move cursor to start of input |
| `End`, `Ctrl+E` | `MoveCursorToEndCommand` | Move cursor to end of input |
| `Backspace` | `DeleteCharToTheLeftCommand` | Delete character before cursor |
| `Delete` | `DeleteCharToTheRightCommand` | Delete character at cursor |
| `Enter` | `ExecuteCommand` | Submit the current input |
| `Shift+Enter` / pasted `Enter` | `InsertCharacterCommand('\n')` | Insert a newline (`DefaultKeyMap` only) |

### `HistoryStatus`

Stores submitted inputs in `InputHistory` and lets the user navigate them.

`HistoryStatus.DefaultKeyMap(basic, history)`:

| Keys | Command | Behavior |
| --- | --- | --- |
| `UpArrow`, `Ctrl+K` | `HistoryUpCommand` | Previous history entry |
| `DownArrow`, `Ctrl+J` | `HistoryDownCommand` | Next history entry |

### `AutocompleteStatus`

Completes the word immediately preceding the cursor against `Completions`. You can update `Completions` dynamically between `Run()` calls.

`AutocompleteStatus.DefaultKeyMap(autocomplete, basic)`:

| Keys | Command | Behavior |
| --- | --- | --- |
| `Tab` | `AutocompleteForwardCommand` | Cycle forward through matching completions |
| `Shift+Tab` | `AutocompleteBackwardCommand` | Cycle backward through matching completions |

## Extending InteractivePrompt

### 1. Adding or Customizing KeyMaps

`KeyMap` supports single keys, modifier combinations, predicate conditions, and multi-key chords:

```csharp
using Icm;
using Icm.Commands;

var basic = new BasicStatus();

KeyMap[] keyMaps =
[
    ..BasicStatus.NoMultilineKeyMap(basic),

    // Single key
    new(ConsoleKey.Escape, new ExecuteCommand(basic, "quit")),

    // Modifier + key
    new(ConsoleModifiers.Control, ConsoleKey.D, new ExecuteCommand(basic, "exit")),

    // Predicate-based key condition
    new(
        new FuncKeyCondition("Ctrl+Enter", key => key is { Key: ConsoleKey.Enter, Modifiers: ConsoleModifiers.Control }),
        new ExecuteCommand(basic)),

    // Multi-key chord: Ctrl+X followed by Ctrl+C
    new(
        new ExecuteCommand(basic, "quit"),
        new SimpleKeyCondition(ConsoleKey.X, ConsoleModifiers.Control),
        new SimpleKeyCondition(ConsoleKey.C, ConsoleModifiers.Control)),
];
```

### 2. Creating a Custom Command

Inherit from `CommandBase` (or implement `ICommand`), mutate `BasicStatus`, and call `RewriteLine()` when the buffer changes.

```csharp
using Icm.Commands;

public sealed class ClearLineCommand(BasicStatus mainStatus) : CommandBase
{
    public override ICommandStatus Status => mainStatus;

    public override void Run()
    {
        mainStatus.Input.Clear();
        mainStatus.InputPosition = 0;
        mainStatus.RewriteLine();
    }
}
```

Bind it in your key maps:

```csharp
new KeyMap(ConsoleModifiers.Control, ConsoleKey.U, new ClearLineCommand(basic))
```

### 3. Creating a Custom Status (Stateful Feature)

When a feature needs state across keystrokes or across `Run()` calls, implement `ICommandStatus` and expose a `DefaultKeyMap` factory alongside your commands:

```csharp
using Icm;
using Icm.Commands;

public sealed class KillRingStatus : ICommandStatus
{
    public string? LastKilledText { get; set; }

    public void Start()
    {
        // Called before each prompt starts.
    }

    public void Reset(string output)
    {
        // Called after the user submits input.
    }

    public static KeyMap[] DefaultKeyMap(BasicStatus basic, KillRingStatus killRing) =>
    [
        new(ConsoleModifiers.Control, ConsoleKey.K, new KillToEndCommand(basic, killRing)),
        new(ConsoleModifiers.Control, ConsoleKey.Y, new YankCommand(basic, killRing)),
    ];
}

public sealed class KillToEndCommand(BasicStatus basic, KillRingStatus killRing) : CommandBase
{
    public override ICommandStatus Status => killRing;

    public override void Run()
    {
        if (basic.InputPosition >= basic.Input.Count)
        {
            return;
        }

        var count = basic.Input.Count - basic.InputPosition;
        var killed = new char[count];
        for (var i = 0; i < count; i++)
        {
            killed[i] = basic.Input[basic.InputPosition];
            basic.Input.RemoveAt(basic.InputPosition);
        }

        killRing.LastKilledText = new string(killed);
        basic.RewriteLine();
    }
}

public sealed class YankCommand(BasicStatus basic, KillRingStatus killRing) : CommandBase
{
    public override ICommandStatus Status => killRing;

    public override void Run()
    {
        if (string.IsNullOrEmpty(killRing.LastKilledText))
        {
            return;
        }

        foreach (var c in killRing.LastKilledText)
        {
            basic.Input.Insert(basic.InputPosition++, c);
        }

        basic.RewriteLine();
    }
}
```

Then include `..KillRingStatus.DefaultKeyMap(basic, killRing)` in your `KeyMap[]` array—`InteractivePrompt` will automatically register `killRing` and invoke its `Start()` and `Reset(output)` lifecycle methods.

### 4. Custom Key Conditions

For reusable matching logic beyond `SimpleKeyCondition` and `FuncKeyCondition`, implement `IKeyCondition`:

```csharp
using Icm;

public sealed class CharKeyCondition(char expected) : IKeyCondition
{
    public bool IsMatch(ConsoleKeyInfo key) => key.KeyChar == expected;

    public override string ToString() => $"'{expected}'";
}
```

## Running the Example

The repository includes a runnable console demo in [`Example/Program.cs`](Example/Program.cs):

```bash
dotnet run --project Example
```

## Building from Source

```bash
dotnet build
```

## Contributing

Issues and pull requests are welcome at [github.com/icalvo/InteractivePrompt](https://github.com/icalvo/InteractivePrompt).

## License

MIT — see [LICENSE](LICENSE) for details.
