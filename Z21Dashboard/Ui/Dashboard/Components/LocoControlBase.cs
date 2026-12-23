using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.Localization;
using Z21Client;
using Z21Client.Infrastructure;
using Z21Client.Models;
using Z21Dashboard.Helpers;
using Z21Dashboard.Locomotives.Interfaces;
using Z21Dashboard.Locomotives.Models;
using Z21Dashboard.Ui.Dashboard.Widgets;

namespace Z21Dashboard.Ui.Dashboard.Components;

/// <summary>
/// Provides the shared state and behavior for locomotive-control dashboard widgets.
/// Derived components supply the presentation markup and widget-specific title number.
/// </summary>
public abstract class LocoControlBase : ComponentBase, IDisposable
{
    /// <summary>
    /// Gets the client used to communicate with the Z21 command station.
    /// </summary>
    [Inject]
    protected IZ21Client Z21Client { get; set; } = default!;

    /// <summary>
    /// Gets the service used to load and persist locomotive metadata.
    /// </summary>
    [Inject]
    protected ILocoMetadataService LocoMetadataService { get; set; } = default!;

    [Inject]
    private ILocoOperatingTimeService OperatingTimeService { get; set; } = default!;

    [Inject]
    private IStringLocalizer<LocoControlResources> LocoControlLocalizer { get; set; } = default!;

    /// <summary>
    /// Gets the localizer used by derived Razor components.
    /// </summary>
    protected IStringLocalizer Localizer => LocoControlLocalizer;

    /// <summary>
    /// Gets or sets the callback invoked when pointer input starts on the widget header.
    /// </summary>
    [Parameter]
    public EventCallback<MouseEventArgs> OnHeaderMouseDown { get; set; }

    /// <summary>
    /// Gets or sets the callback invoked when the widget should move to the front.
    /// </summary>
    [Parameter]
    public EventCallback OnBringToFront { get; set; }

    /// <summary>
    /// Gets a value indicating whether locomotive controls are unavailable.
    /// </summary>
    protected bool _isLocked => Z21Client.Z21Code?.LockState is Z21LockState.Locked || _activeAddress == 0;

    protected ushort _activeAddress;
    protected ushort _inputAddress;
    protected string _locoName = "-";
    protected byte _speedSteps = 0;
    protected byte _currentSpeed = 0;
    protected DrivingDirection _direction = DrivingDirection.Forward;
    protected bool[] _activeFunctions = new bool[32];

    protected TrackPowerState? _trackPowerState;
    private bool _emergencyStop;

    private readonly Debouncer _addressDebouncer = new(TimeSpan.FromMilliseconds(1500));
    private readonly Debouncer _speedDebouncer = new(TimeSpan.FromMilliseconds(150));

    protected bool _isDialogOpen;
    protected LocoInfo? _selectedLocoForEdit;
    protected LocoMetadata _editableMetadata = new();
    protected long _timeSinceServiceSeconds;
    protected bool _servicePerformed;
    protected LocoMode _selectedLocoMode;
    protected NativeSpeedSteps _selectedSpeedSteps;

    /// <summary>
    /// Describes a protocol and speed-step option shown in the settings dialog.
    /// </summary>
    /// <param name="Value">The value used by the protocol selector.</param>
    /// <param name="DisplayName">The localized or user-facing option name.</param>
    /// <param name="LocoMode">The locomotive mode represented by the option.</param>
    /// <param name="SpeedSteps">The native speed-step setting represented by the option.</param>
    protected record ProtocolOption(
        string Value,
        string DisplayName,
        LocoMode LocoMode,
        NativeSpeedSteps SpeedSteps);

    /// <summary>
    /// Gets the protocol options available in the current Z21 context.
    /// </summary>
    protected List<ProtocolOption> _protocolOptions = [];

    /// <summary>
    /// Gets the number of function controls supported by the connected firmware.
    /// </summary>
    protected int _functionsToShow =>
        Z21Client.HardwareInfo?.FwVersion.Version >= Z21FirmwareVersions.V1_42 ? 32 : 29;

    /// <summary>
    /// Subscribes to Z21 and metadata events and requests the initial command-station state.
    /// </summary>
    protected override void OnInitialized()
    {
        Z21Client.OnLocoInfoReceived += OnLocoInfoReceived;
        Z21Client.OnTrackPowerInfoReceived += OnTrackPowerInfoReceived;
        Z21Client.OnEmergencyStopReceived += OnEmergencyStopReceived;
        Z21Client.OnSystemStateChanged += OnSystemStateChanged;
        LocoMetadataService.OnMetadataUpdated += OnMetadataUpdated;
        _ = Z21Client.GetZ21CodeAsync();
        _ = Z21Client.GetSystemStateAsync();
    }

    private async void OnEmergencyStopReceived(object? sender, EventArgs e)
    {
        _emergencyStop = true;
        await InvokeAsync(StateHasChanged);
    }

    private async void OnMetadataUpdated()
    {
        _locoName = await LocoMetadataService.GetDisplayNameAsync(
            _activeAddress,
            prefixWithAddress: false);
        await InvokeAsync(StateHasChanged);
    }

    private async void OnSystemStateChanged(object? sender, SystemState e)
    {
        Z21Client.OnSystemStateChanged -= OnSystemStateChanged;
        _trackPowerState = e.CentralState.TrackVoltageOff ? TrackPowerState.Off : TrackPowerState.On;
        _emergencyStop = e.CentralState.EmergencyStop;
        await InvokeAsync(StateHasChanged);
    }

    private async void OnTrackPowerInfoReceived(object? sender, TrackPowerInfo e)
    {
        _trackPowerState = e.State;
        if (_trackPowerState is TrackPowerState.On)
        {
            _emergencyStop = false;
        }

        await InvokeAsync(StateHasChanged);
    }

    private async void OnLocoInfoReceived(object? sender, LocoInfo e)
    {
        if (e.Address != _activeAddress)
        {
            return;
        }

        _selectedLocoForEdit = e;
        _speedSteps = e.SpeedStepsNumeric;
        _currentSpeed = e.CurrentSpeed;
        _direction = e.Direction;
        UpdateFunctionStates(e.Functions);
        await InvokeAsync(StateHasChanged);
    }

    /// <summary>
    /// Handles address input and debounces activation of the entered locomotive.
    /// </summary>
    /// <param name="e">The input change event.</param>
    protected void OnAddressInput(ChangeEventArgs e)
    {
        if (ushort.TryParse(e.Value?.ToString(), out ushort newAddress) && newAddress > 0)
        {
            if (newAddress > Limits.HighestLongAddress)
            {
                _inputAddress = 0;
                return;
            }

            _inputAddress = newAddress;
            _addressDebouncer.Debounce(async () => await SetActiveAddress(newAddress));
        }
    }

    private async Task SetActiveAddress(ushort address)
    {
        if (_activeAddress == address)
        {
            return;
        }

        _activeAddress = address;
        _speedSteps = 128;
        _currentSpeed = 0;
        _direction = DrivingDirection.Forward;
        _locoName = await LocoMetadataService.GetDisplayNameAsync(
            _activeAddress,
            prefixWithAddress: false);
        Array.Clear(_activeFunctions, 0, _activeFunctions.Length);
        _ = Z21Client.GetLocoInfoAsync(_activeAddress);
        await InvokeAsync(StateHasChanged);
    }

    /// <summary>
    /// Updates the displayed speed and debounces the drive command sent to the Z21.
    /// </summary>
    /// <param name="e">The range-input change event.</param>
    protected void OnSpeedChanged(ChangeEventArgs e)
    {
        if (byte.TryParse(e.Value?.ToString(), out byte newSpeed))
        {
            _currentSpeed = newSpeed;
            _speedDebouncer.Debounce(async () =>
            {
                if (_activeAddress > 0 && _selectedLocoForEdit is not null)
                {
                    await Z21Client.SetLocoDriveAsync(
                        _activeAddress,
                        _currentSpeed,
                        _selectedLocoForEdit.NativeSpeedSteps,
                        _direction,
                        _selectedLocoForEdit.LocomotiveMode is null
                            ? LocoMode.DCC
                            : (LocoMode)_selectedLocoForEdit.LocomotiveMode);
                }
            });
        }
    }

    /// <summary>
    /// Sets the active locomotive's driving direction at its current speed.
    /// </summary>
    /// <param name="newDirection">The direction to apply.</param>
    protected async Task SetDirectionAsync(DrivingDirection newDirection)
    {
        if (_activeAddress == 0 || _selectedLocoForEdit is null)
        {
            return;
        }

        _direction = newDirection;
        await Z21Client.SetLocoDriveAsync(
            _activeAddress,
            _currentSpeed,
            _selectedLocoForEdit.NativeSpeedSteps,
            _direction,
            _selectedLocoForEdit.LocomotiveMode is null
                ? LocoMode.DCC
                : (LocoMode)_selectedLocoForEdit.LocomotiveMode);
        StateHasChanged();
    }

    /// <summary>
    /// Toggles a function on the active locomotive.
    /// </summary>
    /// <param name="functionIndex">The zero-based function index.</param>
    protected async Task ToggleFunctionAsync(int functionIndex)
    {
        if (_activeAddress == 0)
        {
            return;
        }

        await Z21Client.SetLocoFunctionAsync(_activeAddress, (byte)functionIndex);
    }

    /// <summary>
    /// Enables track power.
    /// </summary>
    protected async Task SetTrackPowerOn() => await Z21Client.SetTrackPowerOnAsync();

    /// <summary>
    /// Disables track power.
    /// </summary>
    protected async Task SetTrackPowerOff() => await Z21Client.SetTrackPowerOffAsync();

    /// <summary>
    /// Determines whether a locomotive function is active.
    /// </summary>
    /// <param name="functionIndex">The zero-based function index.</param>
    /// <returns><see langword="true"/> when the function is active; otherwise, <see langword="false"/>.</returns>
    protected bool IsFunctionActive(int functionIndex)
    {
        if (functionIndex < 0 || functionIndex >= _activeFunctions.Length)
        {
            return false;
        }

        return _activeFunctions[functionIndex];
    }

    /// <summary>
    /// Determines whether a function control is unavailable for the active locomotive.
    /// </summary>
    /// <param name="functionIndex">The zero-based function index.</param>
    /// <returns><see langword="true"/> when the function cannot be controlled; otherwise, <see langword="false"/>.</returns>
    protected bool IsFunctionDisabled(int functionIndex)
    {
        if (_isLocked)
        {
            return true;
        }

        if (_selectedLocoForEdit?.LocomotiveMode is LocoMode.MM)
        {
            if (_selectedLocoForEdit.Protocol is LocomotiveProtocol.MM1_14)
            {
                return functionIndex != 0;
            }

            return functionIndex > 4;
        }

        return false;
    }

    private void UpdateFunctionStates(bool[] functions)
    {
        if (functions is null)
        {
            return;
        }

        Array.Clear(_activeFunctions, 0, _activeFunctions.Length);
        int lengthToCopy = Math.Min(functions.Length, _activeFunctions.Length);
        Array.Copy(functions, _activeFunctions, lengthToCopy);
    }

    /// <summary>
    /// Loads the active locomotive's metadata and opens the settings dialog.
    /// </summary>
    protected void OpenEditDialog()
    {
        if (_selectedLocoForEdit is null)
        {
            return;
        }

        _editableMetadata = LocoMetadataService.GetMetadata(_selectedLocoForEdit.Address) ?? new();

        var trackedLoco = OperatingTimeService
            .GetTrackedLocos()
            .FirstOrDefault(loco => loco.LocoAddress == _selectedLocoForEdit.Address);
        _timeSinceServiceSeconds = trackedLoco?.OperatingSecondsSinceService ?? 0;

        _servicePerformed = false;
        _selectedSpeedSteps = _selectedLocoForEdit.NativeSpeedSteps;
        _selectedLocoMode = (LocoMode)_selectedLocoForEdit.LocomotiveMode!;

        SetProtocolOptions();
        _isDialogOpen = true;
    }

    private void SetProtocolOptions()
    {
        _protocolOptions = [];

        if (Z21Client.Z21Code?.LockState is Z21LockState.Locked)
        {
            if (Z21Client.Capabilities is null ||
                Z21Client.Capabilities.Protocols is Protocols.DCC or Protocols.DCC_MM)
            {
                _protocolOptions.Add(new("DCC", "DCC", LocoMode.DCC, NativeSpeedSteps.Unknown));
            }

            if (_selectedLocoForEdit?.Address <= Limits.HighestMärklinMotorolaAddress)
            {
                if (Z21Client.Capabilities is null ||
                    Z21Client.Capabilities.Protocols is Protocols.MM or Protocols.DCC_MM)
                {
                    _protocolOptions.Add(new("MM", "MM", LocoMode.MM, NativeSpeedSteps.Unknown));
                }
            }
        }
        else
        {
            if (Z21Client.Capabilities is null ||
                Z21Client.Capabilities.Protocols is Protocols.DCC or Protocols.DCC_MM)
            {
                _protocolOptions.AddRange((ProtocolOption[])[
                    new("DCC14", "DCC 14", LocoMode.DCC, SpeedSteps: NativeSpeedSteps.Steps14),
                    new("DCC28", "DCC 28", LocoMode.DCC, NativeSpeedSteps.Steps28),
                    new("DCC128", "DCC 128", LocoMode.DCC, NativeSpeedSteps.Steps128)
                ]);
            }

            if (_selectedLocoForEdit?.Address <= Limits.HighestMärklinMotorolaAddress)
            {
                if (Z21Client.Capabilities is null ||
                    Z21Client.Capabilities.Protocols is Protocols.MM or Protocols.DCC_MM)
                {
                    _protocolOptions.AddRange((ProtocolOption[])[
                        new("MM114", "MM1 14", LocoMode.MM, NativeSpeedSteps.Steps14),
                        new("MM214", "MM2 14", LocoMode.MM, NativeSpeedSteps.Steps28),
                        new("MM228", "MM2 28", LocoMode.MM, NativeSpeedSteps.Steps128)
                    ]);
                }
            }
        }
    }

    /// <summary>
    /// Closes the settings dialog and clears its editable metadata.
    /// </summary>
    protected void CloseEditDialog()
    {
        _isDialogOpen = false;
        _editableMetadata = new();
    }

    /// <summary>
    /// Saves locomotive metadata and protocol settings, optionally resetting its service counter.
    /// </summary>
    protected async Task SaveSettingsAsync()
    {
        if (_selectedLocoForEdit is null)
        {
            return;
        }

        await LocoMetadataService.SaveMetadataAsync(
            _selectedLocoForEdit.Address,
            _editableMetadata);

        if (_servicePerformed)
        {
            OperatingTimeService.ResetServiceCounter(_selectedLocoForEdit.Address);
        }

        await Z21Client.SetLocoModeAsync(_selectedLocoForEdit.Address, _selectedLocoMode);

        if (Z21Client.Z21Code?.LockState is not Z21LockState.Locked)
        {
            await Z21Client.SetLocoDriveAsync(
                _selectedLocoForEdit.Address,
                0,
                _selectedSpeedSteps,
                _selectedLocoForEdit.Direction,
                _selectedLocoMode);
        }

        _selectedLocoForEdit = _selectedLocoForEdit with
        {
            LocomotiveMode = _selectedLocoMode,
            NativeSpeedSteps = _selectedSpeedSteps
        };

        await Z21Client.GetLocoInfoAsync(_selectedLocoForEdit.Address);
        CloseEditDialog();
    }

    /// <summary>
    /// Applies the protocol and speed-step values selected in the settings dialog.
    /// </summary>
    /// <param name="e">The selector change event.</param>
    protected void OnProtocolSelectionChanged(ChangeEventArgs e)
    {
        string value = string.IsNullOrEmpty(e.Value?.ToString()) ? string.Empty : e.Value.ToString()!;
        var selectedOption = _protocolOptions.FirstOrDefault(option => option.Value == value);
        if (selectedOption is not null)
        {
            _selectedLocoMode = selectedOption.LocoMode;
            _selectedSpeedSteps = selectedOption.SpeedSteps;
        }
    }

    /// <summary>
    /// Determines whether a protocol option matches the current settings.
    /// </summary>
    /// <param name="option">The option to compare.</param>
    /// <returns><see langword="true"/> when the option is selected; otherwise, <see langword="false"/>.</returns>
    protected bool IsSelected(ProtocolOption option)
    {
        if (Z21Client.Z21Code!.LockState is not Z21LockState.Locked)
        {
            return option.LocoMode == _selectedLocoMode && option.SpeedSteps == _selectedSpeedSteps;
        }

        return option.LocoMode == _selectedLocoMode;
    }

    /// <summary>
    /// Gets the Bootstrap class representing the current track-power and emergency-stop state.
    /// </summary>
    /// <returns>The class to apply to the track-power-on button.</returns>
    protected string GetTrackPowerOnBtnClass()
    {
        if (_trackPowerState is TrackPowerState.On)
        {
            return _emergencyStop ? "btn-light-success" : "btn-success";
        }

        return "btn-outline-success";
    }

    /// <summary>
    /// Formats locomotive operating time as hours, minutes, and seconds.
    /// </summary>
    /// <param name="totalSeconds">The operating time in seconds.</param>
    /// <returns>The formatted time in <c>HH:mm:ss</c> form.</returns>
    protected static string FormatOperatingTime(long totalSeconds)
    {
        var timeSpan = TimeSpan.FromSeconds(totalSeconds);
        return $"{(int)timeSpan.TotalHours:D2}:{timeSpan.Minutes:D2}:{timeSpan.Seconds:D2}";
    }

    /// <summary>
    /// Unsubscribes the component from client and metadata events.
    /// </summary>
    public void Dispose()
    {
        Z21Client.OnLocoInfoReceived -= OnLocoInfoReceived;
        Z21Client.OnTrackPowerInfoReceived -= OnTrackPowerInfoReceived;
        Z21Client.OnEmergencyStopReceived -= OnEmergencyStopReceived;
        Z21Client.OnSystemStateChanged -= OnSystemStateChanged;
        LocoMetadataService.OnMetadataUpdated -= OnMetadataUpdated;
    }
}
