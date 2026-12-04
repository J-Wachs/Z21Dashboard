using System.Text.Json.Serialization;
using Z21Dashboard.NmraDccStandard.Models;

namespace Z21Dashboard.LocomotiveDecoders.Models;

/// <summary>
/// Values for the bit in question
/// </summary>
public class CvContentBits
{
    [JsonPropertyName("bit")]
    public byte Bit { get; set; }

    [JsonPropertyName("bit_to")]
    public byte? BitTo { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("value")]
    public CvValue? Value { get; set; }

    [JsonPropertyName("values")]
    public Dictionary<byte, string>? Values { get; set; }
}
