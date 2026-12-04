using System.Net.Http.Json;
using System.Text.Json;

namespace RAGChatbot.Services;

/// <summary>
/// Calls Microsoft Foundry using its Azure OpenAI deployment-based REST routes.
/// Base endpoint example:
/// https://your-foundry-resource.services.ai.azure.com
/// </summary>
public sealed class FoundryInferenceClient
{
    private const string ApiVersion = "2024-10-21";

    private readonly HttpClient _httpClient;
    private readonly string _endpoint;
    private readonly string _apiKey;
    private readonly string _chatDeployment;
    private readonly string _embeddingDeployment;
    private readonly ILogger<FoundryInferenceClient> _logger;

    public FoundryInferenceClient(
        HttpClient httpClient,
        IConfiguration configuration,
        ILogger<FoundryInferenceClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;

        _endpoint = configuration["AzureOpenAI:Endpoint"]?.Trim().TrimEnd('/')
            ?? throw new InvalidOperationException("AzureOpenAI:Endpoint is missing.");

        _apiKey = configuration["AzureOpenAI:ApiKey"]
            ?? throw new InvalidOperationException(
                "AzureOpenAI:ApiKey is missing. Set it in .NET User Secrets or an environment variable.");

        _chatDeployment = configuration["AzureOpenAI:ChatDeployment"]
            ?? throw new InvalidOperationException("AzureOpenAI:ChatDeployment is missing.");

        _embeddingDeployment = configuration["AzureOpenAI:EmbeddingDeployment"]
            ?? throw new InvalidOperationException("AzureOpenAI:EmbeddingDeployment is missing.");

        if (!Uri.TryCreate(_endpoint, UriKind.Absolute, out var endpointUri) ||
            endpointUri.Scheme != Uri.UriSchemeHttps)
        {
            throw new InvalidOperationException(
                "AzureOpenAI:Endpoint must be a valid HTTPS Microsoft Foundry resource endpoint, " +
                "for example https://your-resource.services.ai.azure.com. Do not append /models.");
        }

        _logger.LogInformation(
            "FoundryInferenceClient initialized. Endpoint={Endpoint}; ChatDeployment={ChatDeployment}; EmbeddingDeployment={EmbeddingDeployment}",
            _endpoint,
            _chatDeployment,
            _embeddingDeployment);
    }

    public async Task<float[]> GenerateEmbeddingAsync(
        string text,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(text))
            throw new ArgumentException("Text to embed cannot be empty.", nameof(text));

        // Deployment-based Azure OpenAI embeddings route.
        // The deployment name is in the URL, so it is not sent as a model field.
        var route =
            $"/openai/deployments/{Uri.EscapeDataString(_embeddingDeployment)}/embeddings?api-version={ApiVersion}";

        var payload = new
        {
            input = new[] { text }
        };

        using var response = await SendAsync(route, payload, cancellationToken);
        using var document = await JsonDocument.ParseAsync(
            await response.Content.ReadAsStreamAsync(cancellationToken),
            cancellationToken: cancellationToken);

        var vector = document.RootElement
            .GetProperty("data")[0]
            .GetProperty("embedding");

        var embedding = vector.EnumerateArray()
            .Select(value => value.GetSingle())
            .ToArray();

        _logger.LogInformation(
            "Successfully generated embedding with dimension {Dimension}",
            embedding.Length);

        return embedding;
    }

    public async Task<string> GetChatCompletionAsync(
        string systemPrompt,
        string userPrompt,
        CancellationToken cancellationToken = default)
    {
        // OpenAI v1 Chat Completions route. GPT-5 deployments are passed
        // in the model field, and this v1 route does not need api-version.
        const string route = "/openai/v1/chat/completions";

        // GPT-5 models use max_completion_tokens rather than max_tokens.
        // Temperature is intentionally omitted.
        var payload = new
        {
            model = _chatDeployment,
            messages = new object[]
            {
                new { role = "system", content = systemPrompt },
                new { role = "user", content = userPrompt }
            },
            max_completion_tokens = 2000
        };

        using var response = await SendAsync(route, payload, cancellationToken);
        using var document = await JsonDocument.ParseAsync(
            await response.Content.ReadAsStreamAsync(cancellationToken),
            cancellationToken: cancellationToken);

        var choices = document.RootElement.GetProperty("choices");
        if (choices.GetArrayLength() == 0)
        {
            throw new InvalidOperationException(
                "Microsoft Foundry returned an empty chat completion.");
        }

        var message = choices[0].GetProperty("message");

        if (!message.TryGetProperty("content", out var content) ||
            content.ValueKind == JsonValueKind.Null)
        {
            throw new InvalidOperationException(
                "Microsoft Foundry returned no text content. Check the chat deployment and response format.");
        }

        return content.GetString() ?? string.Empty;
    }

    private async Task<HttpResponseMessage> SendAsync(
        string route,
        object payload,
        CancellationToken cancellationToken)
    {
        var requestUri = $"{_endpoint}{route}";

        using var request = new HttpRequestMessage(HttpMethod.Post, requestUri);
        request.Headers.TryAddWithoutValidation("api-key", _apiKey);
        request.Content = JsonContent.Create(payload);

        _logger.LogInformation(
            "Sending Foundry request to {EndpointRoute}",
            route);

        var response = await _httpClient.SendAsync(
            request,
            HttpCompletionOption.ResponseHeadersRead,
            cancellationToken);

        if (response.IsSuccessStatusCode)
        {
            _logger.LogInformation(
                "Foundry request succeeded with HTTP {StatusCode}",
                (int)response.StatusCode);

            return response;
        }

        var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);
        var statusCode = (int)response.StatusCode;
        response.Dispose();

        // Do not log the API key or request headers.
        _logger.LogError(
            "Foundry request failed with HTTP {StatusCode}. Route: {Route}. Response: {ResponseBody}",
            statusCode,
            route,
            responseBody);

        throw new HttpRequestException(
            $"Microsoft Foundry request failed (HTTP {statusCode}). " +
            $"Route: {route}. Response: {responseBody}",
            inner: null,
            statusCode: (System.Net.HttpStatusCode)statusCode);
    }
}
