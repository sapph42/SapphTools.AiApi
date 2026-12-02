namespace SapphTools.AiApi;
public class StreamChoice : IChoice {
    private Lazy<Message> _message = new();
    public int Index { get; set; }
    public required Delta Delta { 
        get; 
        set {
            field = value;
            _message = new(() => {
                return new() {
                    Role = MessageRole.assistant,
                    Content = value.Content
                };
            });
        }
    }
    public string? Finish_Reason { get; set; }
    public Message Message => _message.Value;
    public string MessageText => Delta.Content;
}