using System.Text.Json;
using System.Text.Json.Serialization;

namespace SapphTools.AiApi;
public static class SerializerOptions {
    public static readonly JsonSerializerOptions Options = new();
    static SerializerOptions() {
        Options.Converters.Add(
            new JsonStringEnumConverter()
        );
        Options.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
        Options.PropertyNameCaseInsensitive = true;
        Options.PropertyNamingPolicy = new LowerCaseNamingPolicy();
    }
    public static void AddConverter<T>() where T : JsonConverter, new() {
        Options.Converters.Add(new T());
    }
}
