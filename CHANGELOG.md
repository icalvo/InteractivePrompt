# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Fixed

- Enter now submits the input line (key map no longer requires another key to already be queued)

### Changed

- Target .NET 11; package as `Ic.InteractivePrompt` from the SDK-style csproj (MIT, README, icon, symbol package) instead of a `.nuspec`
- GitHub Actions CI on push/PR and a workflow_dispatch NuGet.org publish (OIDC)

### Removed

- Legacy `InteractivePrompt.nuspec` and hand-written `AssemblyInfo.cs`
