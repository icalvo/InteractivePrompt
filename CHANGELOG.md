# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

## [2.0.0-beta02] - 2026-12-20

### Changed

- Target .NET 10 and .NET 11 (`net10.0;net11.0`)
- README: consumer-focused section summarizing differences from sorrell/InteractivePrompt; stable NuGet badge
- NuGet publish uses closed SemVer operations (`Publish.cs` / `CutChangelog.cs` and workflow_dispatch choice); `Publish.cs` waits until the package is indexed on nuget.org

## [2.0.0-beta01] - 2026-12-14

### Changed

- Renamed `InteractivePrompt.Run()` to `ReadLine()`, `ExecuteCommand` to `ReturnCommand`, and `GetCommand()` to `GetResult()` (old names kept as `[Obsolete]` aliases)
- README mission statement: line editor only; editing-focused extensibility; `ReadLine()` returns an unparsed string for other CLI libraries
- Added local `Publish.cs` helper to trigger the NuGet publish workflow

## [1.0.0] - 2026-12-12

### Fixed

- Autocomplete no longer triggers when the cursor is not inside or at the end of a word

## [1.0.0-beta02] - 2026-12-11

### Added

- Automatically redraw the prompt and current input when the terminal window or pane is resized

### Fixed

- Enter now submits the input line (key map no longer requires another key to already be queued)
- The text cursor is visible while typing and stays hidden during line redraws so it doesn't flicker
- Multi-line and wrapped line editing: cursor positioning, Left/Right/Home/End navigation, Backspace/Delete, history recall, pasted newlines, and Enter submission now work across multiple lines

### Changed

- Target .NET 11; package as `Ic.InteractivePrompt` from the SDK-style csproj (MIT, README, icon, symbol package) instead of a `.nuspec`
- GitHub Actions CI on push/PR and a workflow_dispatch NuGet.org publish (OIDC)

### Removed

- Legacy `InteractivePrompt.nuspec` and hand-written `AssemblyInfo.cs`

## [1.0.0-beta01] - 2025-11-28

### Changed

- First NuGet publish of this fork as `Ic.InteractivePrompt` (targets .NET 10)
- Internal line-editor commands restructured into command classes

[Unreleased]: https://github.com/icalvo/InteractivePrompt/compare/5cc3873...HEAD
[2.0.0-beta01]: https://github.com/icalvo/InteractivePrompt/compare/287bb87...5cc3873
[1.0.0]: https://github.com/icalvo/InteractivePrompt/compare/26736ea...287bb87
[1.0.0-beta02]: https://github.com/icalvo/InteractivePrompt/compare/e6ec03e...26736ea
[1.0.0-beta01]: https://github.com/icalvo/InteractivePrompt/tree/e6ec03e
