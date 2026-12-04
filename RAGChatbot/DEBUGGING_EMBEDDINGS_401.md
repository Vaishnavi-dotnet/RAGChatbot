# RAGChatbot – Microsoft Foundry configuration

## Endpoint configuration

This project uses the Foundry resource endpoint with the deployment-based Azure OpenAI routes.

`appsettings.json` contains non-secret settings only:

```json
{
  "AzureOpenAI": {
    "Endpoint": "https://rag-chat-project-resource.services.ai.azure.com",
    "ChatDeployment": "gpt-5-mini",
    "EmbeddingDeployment": "text-embedding-3-small"
  },
  "AzureAISearch": {
    "Endpoint": "https://ragchat-search-2026.search.windows.net",
    "IndexName": "rag-1796210517117",
    "VectorField": "text_vector",
    "ContentField": "chunk",
    "TitleField": "title",
    "TopK": 5
  }
}
```

Do not add `/models` to the endpoint. The client builds the required routes.

## Set secrets

Run these commands from the folder containing `RAGChatbot.csproj`:

```powershell
dotnet user-secrets set "AzureOpenAI:ApiKey" "YOUR_FOUNDRY_RESOURCE_KEY"
dotnet user-secrets set "AzureAISearch:ApiKey" "YOUR_AZURE_AI_SEARCH_QUERY_OR_ADMIN_KEY"
```

The Foundry key must belong to the same Foundry resource as the endpoint. The Search key must belong to `ragchat-search-2026`.

To confirm that the project has a UserSecretsId:

```powershell
dotnet user-secrets list
```

The project file already contains a `UserSecretsId`, so `dotnet user-secrets init` is not needed.

Avoid sharing the output of `dotnet user-secrets list`: it prints secret values. If a key has appeared in a screenshot or shared log, regenerate it in Azure and replace the corresponding local secret.

## Routes used by the updated client

With API version `2024-10-21`, the client calls:

- Embeddings (the route already tested successfully): `/openai/deployments/text-embedding-3-small/embeddings?api-version=2024-10-21`
- Chat (OpenAI v1 route for GPT-5): `/openai/v1/chat/completions`

The embeddings deployment name is in its URL, so its request body contains only `input` as a string array. The chat request uses the OpenAI v1 route and sends the deployment name (`gpt-5-mini`) in the `model` field. The chat request uses `max_completion_tokens` and does not send `temperature`. The API key is sent in the `api-key` request header for both calls.

## AI Search

The AI Search endpoint, index name, vector field, content field, title field, and TopK setting are unchanged. The Search API key remains a separate secret under `AzureAISearch:ApiKey`.

## Run and test

From the directory containing `RAGChatbot.csproj`:

```powershell
dotnet clean
dotnet build
dotnet run
```

Open the HTTPS URL shown in the console (the current launch profile is expected to use port 7205).

If the embedding call succeeds but chat fails, verify that `gpt-5-mini` is deployed and ready in the same Foundry resource, and that the deployment name matches exactly.
