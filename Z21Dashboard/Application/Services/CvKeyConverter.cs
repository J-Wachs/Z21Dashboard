namespace Z21Dashboard.Application.Services;

using System.Text.Json;
using System.Text.Json.Serialization;

/// <summary>
/// Custom JSON key converter. As the CV values dictionary in the LocomotiveDecoderDto
/// class uses a tuple as key, this converter is needed to convert the tuple to a string
/// and back.
/// </summary>
internal class CvKeyConverter
    : JsonConverter<(ushort?, ushort?, ushort)>
{
    public override (ushort?, ushort?, ushort) Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        return ParseKey(reader.GetString()!);
    }

    public override void Write(
        Utf8JsonWriter writer,
        (ushort?, ushort?, ushort) value,
        JsonSerializerOptions options)
    {
        writer.WriteStringValue(FormatKey(value));
    }

    public override (ushort?, ushort?, ushort) ReadAsPropertyName(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        return ParseKey(reader.GetString()!);
    }

    public override void WriteAsPropertyName(
        Utf8JsonWriter writer,
        (ushort?, ushort?, ushort) value,
        JsonSerializerOptions options)
    {
        writer.WritePropertyName(FormatKey(value));
    }

    private static string FormatKey(
        (ushort? High, ushort? Low, ushort Addr) key)
    {
        return $"{key.High}:{key.Low}:{key.Addr}";
    }

    private static (ushort?, ushort?, ushort) ParseKey(string key)
    {
        var parts = key.Split(':');

        if (parts.Length != 3)
            throw new JsonException($"Invalid CV key: {key}");

        ushort? high = string.IsNullOrEmpty(parts[0])
            ? null : ushort.Parse(parts[0]);

        ushort? low = string.IsNullOrEmpty(parts[1])
            ? null : ushort.Parse(parts[1]);

        ushort addr = ushort.Parse(parts[2]);

        return (high, low, addr);
    }
}
