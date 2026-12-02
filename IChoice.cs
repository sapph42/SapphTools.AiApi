namespace SapphTools.AiApi;
public interface IChoice {
    int Index { get; set; }
    Message Message { get; }
    string MessageText { get; }
    string? Finish_Reason { get; set; }
}