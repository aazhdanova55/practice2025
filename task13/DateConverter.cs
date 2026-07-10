using System.Text.Json;
using System.Text.Json.Serialization;
public class DateConverter : JsonConverter<DateTime>
{
    private static string Format = "dd.MM.yyyy"; 

    public override DateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        return DateTime.ParseExact(reader.GetString()!, Format, null);
    }

    public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.ToString(Format));
    }
}