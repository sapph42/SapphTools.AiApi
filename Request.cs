using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace SapphTools.AiApi;

public class Request {
    private Message Prompt = new() { Content = "" };
    private readonly List<Message> MessageHistory = [];
    private static readonly MediaTypeHeaderValue JsonMediaType = new("application/json", "utf-8");
    public required string Model { get; set; }
    public Message[] Messages {
        get {
            List<Message> m = [];
            if (Prompt != null) {
                m.Add(Prompt);
                m.Add(Message.SimCompliance());
            }
            m.AddRange(MessageHistory);
            return [..m];
        }
    }
    public double Temperature { get; set; }
    public bool Stream { get; set; }

    public Request() {
        Stream = true;
        Temperature = 0.0;
    }
    public Request(bool stream) {
        Stream = stream;
        Temperature = 0.0;
    }
    public void AddSystemPrompt(string prompt) {
        Prompt = new() {
            Role = MessageRole.user,
            Content = prompt
        };
    }
    public void AddUserMessage(string message) {
        Message m = new() {
            Role = MessageRole.user,
            Content = message
        };
        MessageHistory.Add(m);
    }
    public void AddResponse(Response response) {
        if (response.Usage.Total_Tokens > 50_000 && MessageHistory.Count > 2) {
            MessageHistory.RemoveAt(0);
            MessageHistory.RemoveAt(0);
        }
        MessageHistory.Add(response.Choices[0].Message);
    }
    public string ToJson() {
        return JsonSerializer.Serialize(this, SerializerOptions.Options);
    }
    public JsonContent ToJsonContent() {
        return JsonContent.Create(this, JsonMediaType, SerializerOptions.Options);
    }
}