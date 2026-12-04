namespace RAGChatbot.Services;

public sealed class EmbeddingService : IEmbeddingService
{
    private readonly FoundryInferenceClient _foundryClient;

    public EmbeddingService(FoundryInferenceClient foundryClient)
    {
        _foundryClient = foundryClient;
    }

    public Task<float[]> GenerateEmbeddingAsync(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            throw new ArgumentException("Text to embed cannot be empty.", nameof(text));
        }

        return _foundryClient.GenerateEmbeddingAsync(text);
    }
}
