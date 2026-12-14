using System.Diagnostics;
using System.Globalization;
using System.Net;
using System.Text.Json;

const string WorkflowFile = "publish.yml";
const string PackageId = "Ic.InteractivePrompt";
const string NuGetFlatContainerBase = "https://api.nuget.org/v3-flatcontainer";

if (args.Length != 1 || string.IsNullOrWhiteSpace(args[0]) || args[0] is "-h" or "--help")
{
    await Console.Error.WriteLineAsync("Usage: dotnet Publish.cs <version>").ConfigureAwait(false);
    return args.Length == 1 && args[0] is "-h" or "--help" ? 0 : 1;
}

var version = args[0].Trim();

var previousRunId = await GetLatestRunIdAsync().ConfigureAwait(false);
Console.WriteLine($"Triggering {WorkflowFile} for version {version}...");

var triggerExit = await RunGhStreamingAsync(["workflow", "run", WorkflowFile, "-f", $"version={version}"]).ConfigureAwait(false);
if (triggerExit != 0)
{
    await Console.Error.WriteLineAsync("Failed to trigger workflow.").ConfigureAwait(false);
    return triggerExit;
}

Console.WriteLine("Waiting for workflow run to start...");
var runId = await WaitForNewRunIdAsync(previousRunId).ConfigureAwait(false);
if (runId is null)
{
    await Console.Error.WriteLineAsync("Timed out waiting for the workflow run to appear.").ConfigureAwait(false);
    return 1;
}

Console.WriteLine($"Watching run {runId}...");
_ = await RunGhStreamingAsync(["run", "watch", runId.Value.ToString(CultureInfo.InvariantCulture), "--exit-status"]).ConfigureAwait(false);

var outcome = await GetRunOutcomeAsync(runId.Value).ConfigureAwait(false);
if (outcome is null)
{
    await Console.Error.WriteLineAsync($"Run {runId} finished, but its outcome could not be retrieved.").ConfigureAwait(false);
    return 1;
}

Console.WriteLine();
Console.WriteLine($"Workflow:   {outcome.DisplayTitle}");
Console.WriteLine($"Run ID:     {runId}");
Console.WriteLine($"Status:     {outcome.Status}");
Console.WriteLine($"Conclusion: {outcome.Conclusion}");
Console.WriteLine($"URL:        {outcome.Url}");

if (!string.Equals(outcome.Conclusion, "success", StringComparison.OrdinalIgnoreCase))
{
    return 1;
}

Console.WriteLine();
Console.WriteLine($"Waiting for {PackageId} {version} to be indexed on nuget.org...");
if (!await WaitForNuGetPackageAsync(version).ConfigureAwait(false))
{
    await Console.Error.WriteLineAsync(
        $"Timed out waiting for {PackageId} {version} to become available on nuget.org.").ConfigureAwait(false);
    return 1;
}

Console.WriteLine($"Package is available: https://www.nuget.org/packages/{PackageId}/{version}");
return 0;

static async Task<long?> GetLatestRunIdAsync()
{
    var (exitCode, stdout) = await RunGhCaptureAsync(
        ["run", "list", "--workflow", WorkflowFile, "--limit", "1", "--json", "databaseId"]).ConfigureAwait(false);

    if (exitCode != 0 || string.IsNullOrWhiteSpace(stdout))
    {
        return null;
    }

    using var doc = JsonDocument.Parse(stdout);
    if (doc.RootElement.ValueKind != JsonValueKind.Array || doc.RootElement.GetArrayLength() == 0)
    {
        return null;
    }

    return doc.RootElement[0].TryGetProperty("databaseId", out var idProp) && idProp.TryGetInt64(out var id)
        ? id
        : null;
}

static async Task<long?> WaitForNewRunIdAsync(long? previousRunId)
{
    var deadline = DateTimeOffset.UtcNow.AddSeconds(60);
    while (DateTimeOffset.UtcNow < deadline)
    {
        var latestId = await GetLatestRunIdAsync().ConfigureAwait(false);
        if (latestId is not null && latestId != previousRunId)
        {
            return latestId;
        }

        await Task.Delay(TimeSpan.FromSeconds(2)).ConfigureAwait(false);
    }

    return null;
}

static async Task<RunOutcome?> GetRunOutcomeAsync(long runId)
{
    var (exitCode, stdout) = await RunGhCaptureAsync(
        ["run", "view", runId.ToString(CultureInfo.InvariantCulture), "--json", "status,conclusion,url,displayTitle"]).ConfigureAwait(false);

    if (exitCode != 0 || string.IsNullOrWhiteSpace(stdout))
    {
        return null;
    }

    using var doc = JsonDocument.Parse(stdout);
    var root = doc.RootElement;
    return new RunOutcome(
        root.TryGetProperty("displayTitle", out var title) ? title.GetString() ?? string.Empty : string.Empty,
        root.TryGetProperty("status", out var status) ? status.GetString() ?? string.Empty : string.Empty,
        root.TryGetProperty("conclusion", out var conclusion) ? conclusion.GetString() ?? string.Empty : string.Empty,
        root.TryGetProperty("url", out var url) ? url.GetString() ?? string.Empty : string.Empty);
}

static async Task<bool> WaitForNuGetPackageAsync(string packageVersion)
{
    // nuget.org validation/indexing usually finishes within ~15 minutes.
    var deadline = DateTimeOffset.UtcNow.AddMinutes(20);
    var pollInterval = TimeSpan.FromSeconds(15);
    // Flat-container path tokens are the package ID and version lowercased with ToLowerInvariant.
    var packageIdLower = ToNuGetFlatContainerToken(PackageId);
    var versionLower = ToNuGetFlatContainerToken(packageVersion);
    var nuspecUrl = $"{NuGetFlatContainerBase}/{packageIdLower}/{versionLower}/{packageIdLower}.nuspec";

    using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };

    var attempt = 0;
    while (DateTimeOffset.UtcNow < deadline)
    {
        attempt++;
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Head, nuspecUrl);
            using var response = await http.SendAsync(request, HttpCompletionOption.ResponseHeadersRead)
                .ConfigureAwait(false);

            if (response.StatusCode == HttpStatusCode.OK)
            {
                Console.WriteLine($"Indexed after {attempt} check(s).");
                return true;
            }

            Console.WriteLine(
                $"Not available yet (HTTP {(int)response.StatusCode}); retrying in {pollInterval.TotalSeconds:0}s...");
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            Console.WriteLine($"NuGet check failed ({ex.Message}); retrying in {pollInterval.TotalSeconds:0}s...");
        }

        var remaining = deadline - DateTimeOffset.UtcNow;
        if (remaining <= TimeSpan.Zero)
        {
            break;
        }

        await Task.Delay(remaining < pollInterval ? remaining : pollInterval).ConfigureAwait(false);
    }

    return false;
}

static string ToNuGetFlatContainerToken(string value) =>
    // NuGet PackageBaseAddress URLs require lowercase tokens (ToLowerInvariant semantics).
    string.Create(value.Length, value, static (span, s) =>
    {
        for (var i = 0; i < s.Length; i++)
        {
            span[i] = char.ToLowerInvariant(s[i]);
        }
    });

static async Task<int> RunGhStreamingAsync(string[] arguments)
{
    using var process = CreateGhProcess(arguments, redirectOutput: false);
    process.Start();
    await process.WaitForExitAsync().ConfigureAwait(false);
    return process.ExitCode;
}

static async Task<(int ExitCode, string StdOut)> RunGhCaptureAsync(string[] arguments)
{
    using var process = CreateGhProcess(arguments, redirectOutput: true);
    process.Start();
    var stdoutTask = process.StandardOutput.ReadToEndAsync();
    var stderrTask = process.StandardError.ReadToEndAsync();
    await process.WaitForExitAsync().ConfigureAwait(false);
    var stdout = await stdoutTask.ConfigureAwait(false);
    _ = await stderrTask.ConfigureAwait(false);
    return (process.ExitCode, stdout);
}

static Process CreateGhProcess(string[] arguments, bool redirectOutput)
{
    var startInfo = new ProcessStartInfo("gh")
    {
        UseShellExecute = false,
        RedirectStandardOutput = redirectOutput,
        RedirectStandardError = redirectOutput,
    };

    foreach (var arg in arguments)
    {
        startInfo.ArgumentList.Add(arg);
    }

    return new Process { StartInfo = startInfo };
}

internal sealed record RunOutcome(string DisplayTitle, string Status, string Conclusion, string Url);
