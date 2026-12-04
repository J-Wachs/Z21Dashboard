using System.Text.Json.Serialization;
using Z21Dashboard.NmraDccStandard.Models;

namespace Z21Dashboard.LocomotiveDecoders.Models;

/// <summary>
/// Values for the bit in question
/// </summary>
public class CvContentBitsDto
{
    [JsonPropertyName("bit")]
    public byte Bit { get; set; }

    [JsonPropertyName("bit_to")]
    public byte? BitTo { get; set; }

    [JsonPropertyName("name")]
    public Dictionary<string, string>? Name { get; set; }

    [JsonPropertyName("value")]
    public CvValueDto? Value { get; set; }

    [JsonPropertyName("values")]
    public Dictionary<byte, Dictionary<string, string>>? Values { get; set; }

    public static implicit operator CvContentBitsDto(NmraDccStandardCvContentBitsDto consistBits)
    {
        return new()
        {
            Bit = consistBits.Bit,
            BitTo = consistBits.BitTo,
            Name = consistBits.Name,
            Value = consistBits.Value is null ? null : new() { Max = consistBits.Value.Max, Min = consistBits.Value.Min },
            Values = consistBits.Values
        };
    }
}
