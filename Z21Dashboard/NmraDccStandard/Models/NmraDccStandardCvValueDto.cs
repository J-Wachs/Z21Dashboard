using System.Text.Json.Serialization;

namespace Z21Dashboard.NmraDccStandard.Models;

/// <summary>
/// This class defines the min and value values allowed based on the 
/// bits stated. If no value is given, it is assumed that the min and 
/// max values are values thac can be calculated from the bits.
/// </summary>
public class NmraDccStandardCvValueDto
{
    [JsonPropertyName("min")]
    public ushort Min { get; set; }

    [JsonPropertyName("max")]
    public ushort Max { get; set; }

}
