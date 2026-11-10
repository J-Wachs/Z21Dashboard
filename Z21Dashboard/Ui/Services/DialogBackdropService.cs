using Z21Client;
using Z21Dashboard.Ui.Dashboard.Components;
using Z21Dashboard.Ui.Interfaces;
using Z21Dashboard.Ui.Models;

namespace Z21Dashboard.Ui.Services;

public class DialogBackdropService(IZ21Client _z21Client): IDialogBackdropService
{
    private readonly IZ21Client _z21Client = _z21Client;

    /// <inheritdoc />
    public async Task<DraggableModal.BackdropScope> GetBackdropScopeForProgrammingAsync(ProgrammingTarget progTarget)
    {
        // As the z21 (white cabinet) does not have a seperate programming track,
        // the entire window is overlayed by the the backdrop of the DraggableModal
        // dialog box.
        if (progTarget is ProgrammingTarget.ProgTrack && _z21Client.Isz21 is true)
        {
            return DraggableModal.BackdropScope.Screen;
        }
        return DraggableModal.BackdropScope.Widget;
    }
}
