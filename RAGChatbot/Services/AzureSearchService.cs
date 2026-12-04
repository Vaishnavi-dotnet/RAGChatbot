
using Azure;
using Azure.Search.Documents;
using Azure.Search.Documents.Models;
using RAGChatbot.Models;

namespace RAGChatbot.Services;

public class AzureSearchService : IAzureSearchService
{
    private readonly SearchClient _searchClient;
    private readonly IConfiguration _configuration;

    public AzureSearchService(IConfiguration configuration)
    {
        _configuration = configuration;

        string endpoint =
            configuration["AzureAISearch:Endpoint"]
            ?? throw new InvalidOperationException(
                "Azure Search endpoint is missing.");

        string indexName =
            configuration["AzureAISearch:IndexName"]
            ?? throw new InvalidOperationException(
                "Azure Search index is missing.");

        string apiKey =
            configuration["AzureAISearch:ApiKey"]
            ?? throw new InvalidOperationException(
                "Azure Search API key is missing.");

        _searchClient = new SearchClient(
            new Uri(endpoint),
            indexName,
            new AzureKeyCredential(apiKey));
    }

    public async Task<List<ChatSource>> SearchAsync(
        float[] embedding)
    {
        string vectorField =
            _configuration["AzureAISearch:VectorField"]!;

        string contentField =
            _configuration["AzureAISearch:ContentField"]!;

        string titleField =
            _configuration["AzureAISearch:TitleField"]!;

        int topK =
            _configuration.GetValue<int>("AzureAISearch:TopK");

        var vectorQuery = new VectorizedQuery(
            embedding.AsMemory())
        {
            KNearestNeighborsCount = topK
        };

        vectorQuery.Fields.Add(vectorField);

        var options = new SearchOptions
        {
            Size = topK
        };

        options.VectorSearch = new VectorSearchOptions();

        options.VectorSearch.Queries.Add(vectorQuery);

        options.Select.Add(contentField);
        options.Select.Add(titleField);

        var response =
            await _searchClient.SearchAsync<SearchDocument>(
                options);

        var sources = new List<ChatSource>();

        await foreach (var result in response.Value.GetResultsAsync())
        {
            var document = result.Document;

            string content =
                document.TryGetValue(contentField, out object? chunk)
                    ? chunk?.ToString() ?? ""
                    : "";

            string title =
                document.TryGetValue(titleField, out object? name)
                    ? name?.ToString() ?? "Unknown document"
                    : "Unknown document";

            sources.Add(new ChatSource
            {
                Title = title,
                Content = content,
                Score = result.Score ?? 0
            });
        }

        return sources;
    }
}
