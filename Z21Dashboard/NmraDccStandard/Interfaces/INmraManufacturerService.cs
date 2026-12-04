using Z21Dashboard.NmraDccStandard.Models;

namespace Z21Dashboard.NmraDccStandard.Interfaces;

public interface INmraManufacturerService
{
    /// <summary>
    /// Gets information about a manufacturer.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    Task<NmraManufacturerCollection.NmraManufacturer?> GetManufacturerAsync(byte id);
}
