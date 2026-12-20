using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

return CutChangelogApp.Run(args);

internal static partial class CutChangelogApp
{
    private const string ChangelogPath = "CHANGELOG.md";
    private const string CsprojPath = "InteractivePrompt/InteractivePrompt.csproj";

    public static int Run(string[] args)
    {
        if (args.Length != 1 || string.IsNullOrWhiteSpace(args[0]) || args[0] is "-h" or "--help")
        {
            Console.Error.WriteLine("Usage: dotnet run --file CutChangelog.cs -- <version>");
            return args.Length == 1 && args[0] is "-h" or "--help" ? 0 : 1;
        }

        var version = args[0].Trim();
        if (!VersionRegex().IsMatch(version))
        {
            Console.Error.WriteLine(
                $"Version '{version}' does not match X.Y.Z or X.Y.Z-betaNN.");
            return 1;
        }

        try
        {
            CutChangelog(version);
            UpdateCsprojVersion(version);
        }
        catch (Exception ex) when (ex is InvalidOperationException or IOException or UnauthorizedAccessException)
        {
            Console.Error.WriteLine(ex.Message);
            return 1;
        }

        Console.WriteLine($"Cut CHANGELOG and set csproj Version to {version}.");
        return 0;
    }

    private static void CutChangelog(string version)
    {
        if (!File.Exists(ChangelogPath))
        {
            throw new InvalidOperationException($"File not found: {ChangelogPath}");
        }

        var text = File.ReadAllText(ChangelogPath);
        var newLine = text.Contains("\r\n", StringComparison.Ordinal) ? "\r\n" : "\n";
        var lines = text.Replace("\r\n", "\n", StringComparison.Ordinal).Split('\n');

        // Split removes a trailing empty entry when the file ends with a newline.
        if (lines.Length > 0 && lines[^1].Length == 0)
        {
            lines = lines[..^1];
        }

        var unreleasedIndex = -1;
        for (var i = 0; i < lines.Length; i++)
        {
            if (lines[i].Equals("## [Unreleased]", StringComparison.Ordinal))
            {
                unreleasedIndex = i;
                break;
            }
        }

        if (unreleasedIndex < 0)
        {
            throw new InvalidOperationException("CHANGELOG.md has no '## [Unreleased]' section.");
        }

        var nextSectionIndex = lines.Length;
        for (var i = unreleasedIndex + 1; i < lines.Length; i++)
        {
            if (lines[i].StartsWith("## [", StringComparison.Ordinal))
            {
                nextSectionIndex = i;
                break;
            }
        }

        var bodyLines = lines[(unreleasedIndex + 1)..nextSectionIndex];
        var hasBullet = false;
        foreach (var line in bodyLines)
        {
            if (line.TrimStart().StartsWith("- ", StringComparison.Ordinal))
            {
                hasBullet = true;
                break;
            }
        }

        if (!hasBullet)
        {
            throw new InvalidOperationException(
                "Unreleased section has no changelog bullets; refusing to cut an empty release.");
        }

        var bodyStart = 0;
        while (bodyStart < bodyLines.Length && string.IsNullOrWhiteSpace(bodyLines[bodyStart]))
        {
            bodyStart++;
        }

        var bodyEnd = bodyLines.Length;
        while (bodyEnd > bodyStart && string.IsNullOrWhiteSpace(bodyLines[bodyEnd - 1]))
        {
            bodyEnd--;
        }

        var date = DateTime.UtcNow.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        var output = new StringBuilder();

        for (var i = 0; i < unreleasedIndex; i++)
        {
            output.Append(lines[i]).Append(newLine);
        }

        output.Append("## [Unreleased]").Append(newLine).Append(newLine);
        output.Append(CultureInfo.InvariantCulture, $"## [{version}] - {date}").Append(newLine);

        if (bodyStart < bodyEnd)
        {
            output.Append(newLine);
            for (var i = bodyStart; i < bodyEnd; i++)
            {
                output.Append(bodyLines[i]).Append(newLine);
            }
        }

        if (nextSectionIndex < lines.Length)
        {
            output.Append(newLine);
            for (var i = nextSectionIndex; i < lines.Length; i++)
            {
                output.Append(lines[i]).Append(newLine);
            }
        }

        File.WriteAllText(ChangelogPath, output.ToString());
    }

    private static void UpdateCsprojVersion(string version)
    {
        if (!File.Exists(CsprojPath))
        {
            throw new InvalidOperationException($"File not found: {CsprojPath}");
        }

        var text = File.ReadAllText(CsprojPath);
        if (!CsprojVersionRegex().IsMatch(text))
        {
            throw new InvalidOperationException(
                $"Could not find a <Version>...</Version> element in {CsprojPath}.");
        }

        var updated = CsprojVersionRegex().Replace(
            text,
            match => string.Concat(match.Groups[1].Value, version, match.Groups[2].Value),
            count: 1);

        File.WriteAllText(CsprojPath, updated);
    }

    [GeneratedRegex(@"^(\d+)\.(\d+)\.(\d+)(?:-beta(\d+))?$", RegexOptions.CultureInvariant)]
    private static partial Regex VersionRegex();

    [GeneratedRegex(@"(<Version>)[^<]+(</Version>)", RegexOptions.CultureInvariant)]
    private static partial Regex CsprojVersionRegex();
}
