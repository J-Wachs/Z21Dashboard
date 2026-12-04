namespace Z21Dashboard.Application.Interfaces;

/// <summary>
/// Defines methods for displaying file and folder pickers to the user and retrieving the selected path.
/// </summary>
/// <remarks>Implementations of this interface typically present a UI dialog to the user for selecting a folder or
/// specifying a file path. Methods return null if the user cancels the operation.</remarks>
internal interface IFileAndFolderService
{
    /// <summary>
    /// Displays a dialog that allows the user to select a folder.
    /// </summary>
    /// <returns>A task that represents the asynchronous operation. The task result contains the path of the selected folder, or
    /// null if the user cancels the operation.</returns>
    Task<string?> PickFolderAsync();
}
