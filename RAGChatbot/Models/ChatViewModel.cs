
namespace RAGChatbot.Models;

public class ChatViewModel
{
    public string Question { get; set; } = string.Empty;

    public string Answer { get; set; } = string.Empty;

    public List<ChatSource> Sources { get; set; } = new();

    public string? ErrorMessage { get; set; }
}
