
using RAGChatbot.Models;

namespace RAGChatbot.Services;

public interface IAzureSearchService
{
    Task<List<ChatSource>> SearchAsync(float[] embedding);
}
