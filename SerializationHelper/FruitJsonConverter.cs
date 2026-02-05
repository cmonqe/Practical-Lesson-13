using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using Practical_Lesson__13.Models;

namespace Practical_Lesson__13.SerializationHelper;

public sealed class FruitJsonConverter : JsonConverter<Fruit>
{
    public override Fruit Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;

        if (!root.TryGetProperty("Type", out var typeProp))
            throw new JsonException("Missing 'Type' discriminator.");

        string type = typeProp.GetString() ?? throw new JsonException("Invalid 'Type'.");

        string name = root.GetProperty("Name").GetString() ?? "";
        string color = root.GetProperty("Color").GetString() ?? "";

        return type switch
        {
            nameof(Fruit) => new Fruit(name, color),
            nameof(Citrus) => new Citrus(
                name,
                color,
                root.GetProperty("VitaminC").GetDouble()
            ),
            _ => throw new JsonException($"Unknown Type: {type}")
        };
    }

    public override void Write(Utf8JsonWriter writer, Fruit value, JsonSerializerOptions options)
    {
        writer.WriteStartObject();

        writer.WriteString("Type", value.GetType().Name);

        writer.WriteString("Name", value.Name);
        writer.WriteString("Color", value.Color);

        if (value is Citrus c)
            writer.WriteNumber("VitaminC", c.VitaminC);

        writer.WriteEndObject();
    }
}
