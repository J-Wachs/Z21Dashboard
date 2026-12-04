namespace Z21Dashboard.NmraDccStandard.Models;

public class NmraManufacturerCollection
{
    public List<NmraManufacturer> IDs { get; set; } = [];
    public record NmraManufacturer(
        int Id,
        string Name,
        string Type
    );
}
