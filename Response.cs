using SapphTools.ConsoleRendering;
using System.Collections;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using static SapphTools.SafeAccess.Safe;

namespace SapphTools.AiApi;

public partial class Response {
    private readonly StringBuilder _sb = new();
    private readonly List<IChoice> _choices = [];
    private readonly StringBuilder _pendingLine = new();
    private static readonly ConsoleRenderer _renderer = new(Console.Out, useColor: true);
    public required string Id { get; set; }

    [JsonPropertyName("object")]
    public required string Objecttype { get; set; }

    public long Created { get; set; }
    public required string Model { get; set; }
    public IChoice[] Choices {
        get {
            return [.. _choices];
        }
        set {
            _choices.AddRange(value);
        }
    }
    public string Message {
        get {
            _sb.Clear();
            string fullMessage = string.Join(string.Empty, Choices.Select(c => c.MessageText));
            string message = NewLinePattern().Replace(fullMessage, Environment.NewLine);
            string[] lines = message.Split(['\n', '\r']);
            foreach (string line in lines) {
                _sb.AppendLine(line);
            }
            return _sb.ToString();
        }
    }
    public Usage Usage { get; set; }

    public static Response? FromJson(string json) {
        return JsonSerializer.Deserialize<Response>(json, SerializerOptions.Options);
    }
    public static Response CreateFromStream(string streamedResponse) {
        Hashtable resp = JsonSerializer.Deserialize<Hashtable>(streamedResponse, SerializerOptions.Options)
            ?? throw new InvalidDataException("Response could not be deserialized to a hashtable");
        if (resp.Count == 0) {
            throw new InvalidDataException("Response hashtable had no contents");
        }
        string? id, model, objectType;
        id = SafeGet<string>(SafeGet<JsonElement>(resp, "id"));
        model = SafeGet<string>(SafeGet<JsonElement>(resp, "model"));
        objectType = SafeGet<string>(SafeGet<JsonElement>(resp, "object"));
        if (id is null || model is null || objectType is null) {
            throw new InvalidDataException("Response hashtable missing core values");
        }
        return new() { 
            Id = id,
            Model = model,
            Objecttype = objectType
        };
    }
    public string[] FromStream(string streamedResponse) {
        Hashtable resp = JsonSerializer.Deserialize<Hashtable>(streamedResponse, SerializerOptions.Options) ?? [];
        if (resp.Count == 0) {
            return [];
        }
        if (resp.ContainsKey("usage")) {
            JsonElement usageJe = SafeGet<JsonElement>(resp, "usage");
            Usage = new() {
                Prompt_Tokens = SafeGet<int>(usageJe, "prompt_tokens"),
                Completion_Tokens = SafeGet<int>(usageJe, "completion_tokens"),
                Total_Tokens = SafeGet<int>(usageJe, "total_tokens")
            };
        }
        Created = SafeGet<long>(resp, "created");
        List<string> message = [];
        string? content = null;
        JsonElement choicesJe = SafeGet<JsonElement>(resp, "choices", 0);
        if (SafeGet<string>(choicesJe, "finish_reason") is null && SafeGet<JsonElement>(choicesJe, "delta").GetPropertyCount() >= 1) {
            content = SafeGet<string>(SafeGet<JsonElement>(choicesJe, "delta"), "content");
            if (content is not null) {
                string adjustedMessage = NewLinePattern().Replace(content, "\r");
                message.AddRange(adjustedMessage.Split('\r'));
            }
        }
        StreamChoice choice = new() {
            Index = SafeGet<int>(choicesJe, "index"),
            Delta = new() {
                Content = content ?? ""
            },
            Finish_Reason = SafeGet<string>(choicesJe, "finish_reason")
        };
        _choices.Add(choice);
        return [.. message];
    }
    public void ToConsoleFromStream(string streamedResponse, ConsoleColor defaultForeground) {
        Hashtable resp = JsonSerializer.Deserialize<Hashtable>(streamedResponse, SerializerOptions.Options) ?? [];
        _renderer.DefaultForeground = defaultForeground;
        if (resp.Count == 0) {
            return;
        }
        if (resp.ContainsKey("usage")) {
            JsonElement usageJe = SafeGet<JsonElement>(resp, "usage");
            Usage = new() {
                Prompt_Tokens = SafeGet<int>(usageJe, "prompt_tokens"),
                Completion_Tokens = SafeGet<int>(usageJe, "completion_tokens"),
                Total_Tokens = SafeGet<int>(usageJe, "total_tokens")
            };
        }
        Created = SafeGet<long>(resp, "created");
        List<string> message = [];
        string? content = null;
        JsonElement choicesJe = SafeGet<JsonElement>(resp, "choices", 0);
        if (SafeGet<string>(choicesJe, "finish_reason") is null && SafeGet<JsonElement>(choicesJe, "delta").GetPropertyCount() >= 1) {
            content = SafeGet<string>(SafeGet<JsonElement>(choicesJe, "delta"), "content");
            if (content is not null) {
                string adjustedMessage = NewLinePattern().Replace(content, "\r");
                message.AddRange(adjustedMessage.Split('\r'));
            }
        }
        StreamChoice choice = new() {
            Index = SafeGet<int>(choicesJe, "index"),
            Delta = new() {
                Content = content ?? ""
            },
            Finish_Reason = SafeGet<string>(choicesJe, "finish_reason")
        };
        _choices.Add(choice);
        if (message.Count > 0) {
            _pendingLine.Append(message[0]);
            if (message.Count > 1) {
                _renderer.RenderLine(_pendingLine.ToString());
                _pendingLine.Clear();
                _pendingLine.Append(message[^1]);
            }
            for (int i = 1; i < message.Count - 1; i++) {
                _renderer.RenderLine(message[i]);
            }
        }
        if (!string.IsNullOrWhiteSpace(choice.Finish_Reason) && _pendingLine.Length > 0) {
            _renderer.RenderLine(_pendingLine.ToString());
            _pendingLine.Clear();
            _renderer.ResetStream();
        }
    }

    [GeneratedRegex(@"\r\n|\r|\n")]
    private static partial Regex NewLinePattern();
}