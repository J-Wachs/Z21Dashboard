using Microsoft.AspNetCore.Components;
using Z21Dashboard.Ui.Dashboard.Components;

namespace Z21Dashboard.Ui.Models;

/// <summary>
/// Carries a handle to a <see cref="DashboardWidget"/>'s root element so that a
/// <see cref="DraggableModal"/> used anywhere inside that widget can scope its
/// backdrop (and centering) to the widget's on-screen rectangle instead of the
/// whole viewport. Provided as a cascading value by <see cref="DashboardWidget"/>.
/// </summary>
public sealed class WidgetModalContext
{
    /// <summary>
    /// Reference to the widget's root element. Only valid after the widget has rendered.
    /// </summary>
    public ElementReference WidgetElement { get; internal set; }

    /// <summary>
    /// True once <see cref="WidgetElement"/> has been populated (i.e. the widget has rendered).
    /// </summary>
    public bool IsAvailable { get; internal set; }
}
