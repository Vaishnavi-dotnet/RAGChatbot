
using RAGChatbot.Models;

namespace RAGChatbot.Services;

public interface IRagChatService
{
    Task<ChatViewModel> GetAnswerAsync(string question);
}
