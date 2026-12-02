namespace SapphTools.AiApi;
public class Message {
    public MessageRole Role { get; set; }
    public required string Content { get; set; }
    public static Message SimCompliance() {
        return new Message() {
            Role = MessageRole.assistant,
            Content = "Acknowledged."
        };
    }
}