using System.Text.Json.Serialization;
using Z21Dashboard.NmraDccStandard.Models;

namespace Z21Dashboard.LocomotiveDecoders.Models;

public class CvValue
{
    [JsonPropertyName("min")]
    public ushort? Min { get; set; }

    [JsonPropertyName("max")]
    public ushort? Max { get; set; }
}
