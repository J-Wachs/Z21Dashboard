using Z21Dashboard.Ui.Dashboard.Components;
using Z21Dashboard.Ui.Models;

namespace Z21Dashboard.Ui.Interfaces;

public interface IDialogBackdropService
{
    /// <summary>
    /// Gets the backdrop scope used for dialog box displayed displayed 
    /// during programming of decoders. The value returned depends on a
    /// number of factors, including the programming target and the current
    /// connected cental station type.
    /// </summary>
    /// <param name="progTarget">The programming target.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the backdrop scope.</returns>
    Task<DraggableModal.BackdropScope> GetBackdropScopeForProgrammingAsync(ProgrammingTarget progTarget);
}
