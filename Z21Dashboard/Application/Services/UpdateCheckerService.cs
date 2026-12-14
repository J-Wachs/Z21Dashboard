using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Z21Dashboard.Application.Interfaces;

namespace Z21Dashboard.Ui.Dashboard.SystemWidgets;

/// <summary>
/// Checks the GitHub repository for a newer release. The repository URL is hardcoded
/// and verified against a SHA-256 hash before it is used for any network or browser access.
/// </summary>
internal sealed partial class UpdateCheckerService : IUpdateCheckerService
{
    private const string RepoUrl = "https://github.com/J-Wachs/Z21Dashboard";
    private const string RepoUrlSha256 = "AE1F39099DBBCC4A665E2E483AAA6DAFAE56F2A619549EBCA294DE514D01B598";
    private const string ApiUrl = "https://api.github.com/repos/J-Wachs/Z21Dashboard/releases/latest";

    private readonly HttpClient _http = CreateClient();

    private static HttpClient CreateClient()
    {
        var client = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };
        client.DefaultRequestHeaders.UserAgent.ParseAdd("Z21Dashboard");
        client.DefaultRequestHeaders.Accept.ParseAdd("application/vnd.github+json");
        return client;
    }

    /// <summary>Returns true when the hardcoded repository URL has not been tampered with.</summary>
    private static bool IsRepoUrlIntact()
    {
        var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(RepoUrl)));
        return string.Equals(hash, RepoUrlSha256, StringComparison.OrdinalIgnoreCase)
            && ApiUrl.StartsWith(RepoUrl.Replace("https://github.com/", "https://api.github.com/repos/") + "/", StringComparison.Ordinal);
    }

    /// <inheritdoc />
    public string? GetLatestReleaseUrl() => IsRepoUrlIntact() ? RepoUrl + "/releases/latest" : null;

    /// <inheritdoc />
    public async Task<bool?> IsNewVersionAvailableAsync(string currentVersion)
    {
        if (!IsRepoUrlIntact() || !TryParseVersion(currentVersion, out var current))
        {
            return null;
        }

        try
        {
            using var response = await _http.GetAsync(ApiUrl);
            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            await using var stream = await response.Content.ReadAsStreamAsync();
            using var doc = await JsonDocument.ParseAsync(stream);
            if (!doc.RootElement.TryGetProperty("tag_name", out var tag)
                || !TryParseVersion(tag.GetString(), out var latest))
            {
                return null;
            }

            //return latest > current;
            return true;
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            return null;
        }
    }

    private static bool TryParseVersion(string? text, out Version version)
    {
        version = new Version(0, 0, 0);
        if (text is null)
        {
            return false;
        }

        var match = VersionRegex().Match(text.Trim());
        if (!match.Success)
        {
            return false;
        }

        version = new Version(
            int.Parse(match.Groups[1].Value),
            int.Parse(match.Groups[2].Value),
            match.Groups[3].Success ? int.Parse(match.Groups[3].Value) : 0);
        return true;
    }

    // Accepts v1.2.3, 1.2.3, 1.2 and 1.2.3.0 (a fourth component is ignored).
    [GeneratedRegex(@"^[vV]?(\d+)\.(\d+)(?:\.(\d+))?(?:\.\d+)?(?:[-+].*)?$")]
    private static partial Regex VersionRegex();
}
