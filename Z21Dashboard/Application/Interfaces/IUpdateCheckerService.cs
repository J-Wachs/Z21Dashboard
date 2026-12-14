namespace Z21Dashboard.Application.Interfaces;

public interface IUpdateCheckerService
{
    /// <summary>Returns the verified URL of the latest release page, or null if the integrity check fails.</summary>
    string? GetLatestReleaseUrl();

    /// <summary>
    /// Returns true if a newer release exists, false if not, and null if the check could not be performed.
    /// </summary>
    Task<bool?> IsNewVersionAvailableAsync(string currentVersion);
}
