namespace Z21Dashboard.Application.Interfaces;

internal interface IShutDownService
{
    /// <summary>
    /// Shuts down the service asynchronously.
    /// </summary>
    /// <returns>A task that represents the asynchronous shutdown operation.</returns>
    Task ShutDownAsync();
}
