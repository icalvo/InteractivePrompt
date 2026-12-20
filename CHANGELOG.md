# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Added

- Automatically redraw the prompt and current input when the terminal window or pane is resized

### Fixed

- Enter now submits the input line (key map no longer requires another key to already be queued)
- The text cursor is visible while typing and stays hidden during line redraws so it doesn't flicker
- Multi-line and wrapped line editing: cursor positioning, Left/Right/Home/End navigation, Backspace/Delete, history recall, pasted newlines, and Enter submission now work across multiple lines
- Autocomplete no longer triggers when the cursor is not inside or at the end of a word

### Changed

- Renamed `InteractivePrompt.Run()` to `ReadLine()`, `ExecuteCommand` to `ReturnCommand`, and `GetCommand()` to `GetResult()` (old names kept as `[Obsolete]` aliases)
- README mission statement: line editor only; editing-focused extensibility; `ReadLine()` returns an unparsed string for other CLI libraries; consumer-focused section summarizing differences from sorrell/InteractivePrompt
- Target .NET 10 and .NET 11; package as `Ic.InteractivePrompt` from the SDK-style csproj (MIT, README, icon, symbol package) instead of a `.nuspec`
- GitHub Actions CI on push/PR; NuGet.org publish via workflow_dispatch SemVer operations (OIDC), with local `Publish.cs` / `CutChangelog.cs` helpers

### Removed

- Legacy `InteractivePrompt.nuspec` and hand-written `AssemblyInfo.cs`
