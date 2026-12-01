using System.Text.Json;

namespace Application.Shared;

public static class JsonEnumMapper
{
    public static List<T> FromJson<T>(string json)
        where T : struct, Enum
    {
        return string.IsNullOrWhiteSpace(json)
            ? []
            : JsonSerializer.Deserialize<List<T>>(json) ?? [];
    }
}