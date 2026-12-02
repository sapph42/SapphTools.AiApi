namespace SapphTools.AiApi;

public class Choice : IChoice {
    public int Index { get; set; }
    public required Message Message { get; set; }
    public string? Finish_Reason { get; set; }
    public string MessageText => Message.Content;
}