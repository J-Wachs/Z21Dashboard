using Z21Client;
using Z21Dashboard.Application.Interfaces;
using Z21Dashboard.Application.Models;
using Z21Dashboard.Locomotives.Interfaces;
using Z21Dashboard.Ui.Interfaces;

namespace Z21Dashboard.Application.Services;

internal class ShutDownService(
    IDashboardStateService _dashboardStateService,
    IZ21Client _z21Client,
    ILocoOperatingTimeService _locoOperatingTimeService
    ) : IShutDownService
{
    private IDashboardStateService _dashboardStateService = _dashboardStateService;
    private IZ21Client _z21Client = _z21Client;
    private ILocoOperatingTimeService _locoOperatingTimeService = _locoOperatingTimeService;

    /// <inheritdoc />
    public async Task ShutDownAsync()
    {
        if (_z21Client.IsConnected)
        {
            var dashboardSettings = await _dashboardStateService.GetSettingsAsync();

            switch (dashboardSettings.ShutDownOption)
            {
                case ShutDownOption.EmgStop:
                    await _z21Client.SetEmergencyStopAsync();
                    break;
                case ShutDownOption.EmgStopSetSpeed0:
                    await _z21Client.SetEmergencyStopAsync();
                    await SetSpeedTo0();
                    break;
                case ShutDownOption.TrkPwrOff:
                    await _z21Client.SetTrackPowerOffAsync();
                    break;
                case ShutDownOption.TrkPwrOffSetSpeed0:
                    await _z21Client.SetTrackPowerOffAsync();
                    await SetSpeedTo0();
                    break;
                default:
                    // None or not set, do nothing
                    break;
            }
        }
    }

    /// <summary>
    /// Sets the speed of the lomotive to 0.
    /// Please note, if the connected Z21 is of type z21* (lowercase z) and
    /// it is locked, the setting of speed in this method, will not work.
    /// </summary>
    /// <returns></returns>
    private async Task SetSpeedTo0()
    {
        foreach (var loco in _locoOperatingTimeService.GetTrackedLocos())
        {
            await Task.Delay(100);
            if (loco.CurrentSpeedStep > 0)
            {
                await _z21Client.SetLocoDriveAsync(
                    loco.LocoAddress,
                    speed: 0,
                    loco.NativeSpeedSteps,
                    loco.Direction,
                loco.Protocol
                );
            }
        }
    }
}
