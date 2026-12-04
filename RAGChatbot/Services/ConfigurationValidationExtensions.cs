namespace RAGChatbot.Services;

/// <summary>
/// Extension methods for validating application configuration at startup.
/// </summary>
public static class ConfigurationValidationExtensions
{
    /// <summary>
    /// Validates that all required Azure OpenAI configuration values are present.
    /// Throws InvalidOperationException if any required values are missing.
    /// </summary>
    public static IServiceCollection AddAzureOpenAIValidation(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var endpoint = configuration["AzureOpenAI:Endpoint"];
        var apiKey = configuration["AzureOpenAI:ApiKey"];
        var chatDeployment = configuration["AzureOpenAI:ChatDeployment"];
        var embeddingDeployment = configuration["AzureOpenAI:EmbeddingDeployment"];

        var missingSettings = new List<string>();

        if (string.IsNullOrWhiteSpace(endpoint))
            missingSettings.Add("AzureOpenAI:Endpoint");
        else if (!Uri.TryCreate(endpoint, UriKind.Absolute, out var endpointUri) ||
                 endpointUri.Scheme != Uri.UriSchemeHttps)
            throw new InvalidOperationException(
                "AzureOpenAI:Endpoint must be a valid HTTPS Foundry resource endpoint, " +
                "for example https://your-resource.services.ai.azure.com. Do not append /models.");

        if (string.IsNullOrWhiteSpace(apiKey))
            missingSettings.Add("AzureOpenAI:ApiKey");

        if (string.IsNullOrWhiteSpace(chatDeployment))
            missingSettings.Add("AzureOpenAI:ChatDeployment");

        if (string.IsNullOrWhiteSpace(embeddingDeployment))
            missingSettings.Add("AzureOpenAI:EmbeddingDeployment");

        if (missingSettings.Count > 0)
        {
            var missingList = string.Join(", ", missingSettings);
            throw new InvalidOperationException(
                $"Missing required Azure OpenAI configuration settings: {missingList}. " +
                $"Please ensure these values are set in appsettings.json or user secrets. " +
                $"For development, use 'dotnet user-secrets set' to configure these values. " +
                $"Example: dotnet user-secrets set \"AzureOpenAI:ApiKey\" \"your-key-here\"");
        }

        return services;
    }

    /// <summary>
    /// Validates that all required Azure AI Search configuration values are present.
    /// </summary>
    public static IServiceCollection AddAzureAISearchValidation(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var endpoint = configuration["AzureAISearch:Endpoint"];
        var apiKey = configuration["AzureAISearch:ApiKey"];
        var indexName = configuration["AzureAISearch:IndexName"];

        var missingSettings = new List<string>();

        if (string.IsNullOrWhiteSpace(endpoint))
            missingSettings.Add("AzureAISearch:Endpoint");

        if (string.IsNullOrWhiteSpace(apiKey))
            missingSettings.Add("AzureAISearch:ApiKey");

        if (string.IsNullOrWhiteSpace(indexName))
            missingSettings.Add("AzureAISearch:IndexName");

        if (missingSettings.Count > 0)
        {
            var missingList = string.Join(", ", missingSettings);
            throw new InvalidOperationException(
                $"Missing required Azure AI Search configuration settings: {missingList}. " +
                $"Please ensure these values are set in appsettings.json or user secrets.");
        }

        return services;
    }
}
