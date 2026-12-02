
using Azure.AI.OpenAI;
using OpenAI.Embeddings;

namespace RAGChatbot.Services;

public class EmbeddingService : IEmbeddingService
{
    private readonly EmbeddingClient _embeddingClient;

    public EmbeddingService(
        AzureOpenAIClient client,
        IConfiguration configuration)
    {
        string deployment =
            configuration["AzureOpenAI:EmbeddingDeployment"]
            ?? throw new InvalidOperationException(
                "Embedding deployment is missing.");

        _embeddingClient = client.GetEmbeddingClient(deployment);
    }

    public async Task<float[]> GenerateEmbeddingAsync(string text)
    {
        var response =
            await _embeddingClient.GenerateEmbeddingAsync(text);

        return response.Value.ToFloats().ToArray();
    }
}
