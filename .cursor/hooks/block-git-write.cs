// beforeShellExecution: deny git commit / git push in this repo.
using System.Text.Json;
using System.Text.RegularExpressions;

var raw = Console.In.ReadToEnd();
if (string.IsNullOrWhiteSpace(raw))
{
    Console.WriteLine("""{"permission":"deny","agent_message":"Empty hook input; blocking for safety.","user_message":"Git hook received empty input; command blocked."}""");
    return 0;
}

string command;
try
{
    using var doc = JsonDocument.Parse(raw);
    command = doc.RootElement.TryGetProperty("command", out var cmdProp) && cmdProp.ValueKind == JsonValueKind.String
        ? cmdProp.GetString() ?? string.Empty
        : string.Empty;
}
catch
{
    Console.WriteLine("""{"permission":"deny","agent_message":"Hook JSON parse failed; blocking for safety.","user_message":"Git hook failed to parse input; command blocked."}""");
    return 0;
}

// Match git[/git.exe] with optional -C/--git-dir/--work-tree/-c, then commit|push.
const string denyPattern = @"(?i)\bgit(\.exe)?\b(?:\s+(?:-C\s+\S+|--git-dir=\S+|--work-tree=\S+|-c\s+\S+))*\s+(commit|push)\b";

if (Regex.IsMatch(command, denyPattern))
{
    Console.WriteLine("""{"permission":"deny","user_message":"git commit and git push are blocked in this repo (Cursor hook). Commit/push yourself.","agent_message":"Blocked by project hook: do not run git commit or git push. Leave publishing to the user."}""");
    return 0;
}

Console.WriteLine("""{"permission":"allow"}""");
return 0;
