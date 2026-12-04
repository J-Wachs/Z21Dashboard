using System.Text.Json.Serialization;
using Z21Dashboard.NmraDccStandard.Models;

namespace Z21Dashboard.LocomotiveDecoders.Models;

public class CvValueDto
{
    [JsonPropertyName("min")]
    public ushort? Min { get; set; }

    [JsonPropertyName("max")]
    public ushort? Max { get; set; }

    public static implicit operator CvValueDto(NmraDccStandardCvValueDto value)
    {
        return new()
        {
            Max = value.Max,
            Min = value.Min
        };
    }
}
