# RAG Chatbot -- Azure AI Foundry & Azure AI Search

An **ASP.NET Core MVC (.NET 10)** application that demonstrates a
Retrieval-Augmented Generation (RAG) chatbot using **Azure AI Foundry**,
**Azure AI Search**, and **C#**. Users can ask questions and receive
context-aware answers grounded in documents indexed in Azure AI Search.

## Overview

This project combines document retrieval with generative AI:

1.  A user submits a question through the MVC web application.
2.  The application generates a vector embedding for the question using
    **`text-embedding-3-small`**.
3.  Azure AI Search retrieves relevant document chunks from the
    configured search index.
4.  The retrieved context and the user's question are sent to
    **GPT-5-mini** through Azure AI Foundry.
5.  The model generates a response based on the retrieved information,
    and the application presents the answer to the user.

## Technologies

-   **C#**
-   **ASP.NET Core MVC -- .NET 10**
-   **Azure AI Foundry**
-   **GPT-5-mini** -- response generation
-   **text-embedding-3-small** -- embedding generation
-   **Azure AI Search** -- document retrieval and vector search
-   **.NET User Secrets** -- local development secrets management

## RAG Architecture

``` text
User
 |
 v
ASP.NET Core MVC Chat Interface
 |
 v
Generate question embedding
(text-embedding-3-small)
 |
 v
Azure AI Search
(retrieve relevant document chunks)
 |
 v
Retrieved context + user question
 |
 v
Azure AI Foundry – GPT-5-mini
 |
 v
Context-aware answer
 |
 v
Chat Interface
```

## Key Features

-   Chat-based question-and-answer interface.
-   Embedding generation for user questions.
-   Retrieval of relevant document content from Azure AI Search.
-   AI-generated responses grounded in retrieved context.
-   Separation of application configuration from secret values.
-   Hands-on demonstration of a RAG workflow using Azure services.

## Configuration

The application requires Azure AI Foundry and Azure AI Search
configuration.

Example `appsettings.json` structure (use your own resource values):

``` json
{
  "AzureOpenAI": {
    "Endpoint": "YOUR_AZURE_AI_FOUNDRY_ENDPOINT",
    "ChatDeployment": "gpt-5-mini",
    "EmbeddingDeployment": "text-embedding-3-small"
  },
  "AzureAISearch": {
    "Endpoint": "YOUR_AZURE_AI_SEARCH_ENDPOINT",
    "IndexName": "YOUR_SEARCH_INDEX_NAME"
  }
}
```

Keep API keys and other credentials out of `appsettings.json` and source
control. For local development, configure them with .NET User Secrets
from the directory containing the startup project's `.csproj` file.

Example:

``` powershell
dotnet user-secrets init
dotnet user-secrets set "AzureOpenAI:ApiKey" "YOUR_FOUNDRY_API_KEY"
dotnet user-secrets set "AzureAISearch:ApiKey" "YOUR_SEARCH_QUERY_KEY"
```

The configuration key names must match those read by the application.
Use credentials belonging to the corresponding Azure resources. A Search
query key is intended for search operations; it is not an Azure AI
Foundry key.

## Run Locally

1.  Clone the repository:

    ``` bash
    git clone YOUR_GITHUB_REPOSITORY_URL
    ```

2.  Open the solution in Visual Studio, or navigate to the startup
    project directory.

3.  Configure the Azure AI Foundry and Azure AI Search values as
    described above.

4.  Restore dependencies:

    ``` bash
    dotnet restore
    ```

5.  Build the project:

    ``` bash
    dotnet build
    ```

6.  Run the application:

    ``` bash
    dotnet run
    ```

7.  Open the local URL shown in the terminal and ask a question related
    to the indexed documents.

## Learning Objectives

This project is intended as a hands-on learning exercise covering:

-   Retrieval-Augmented Generation (RAG).
-   Text embeddings and vector representations.
-   Azure AI Search and document retrieval.
-   Connecting an ASP.NET Core application to Azure AI services.
-   Supplying retrieved context to a language model.
-   Secure configuration and local secrets management.
-   Debugging and integrating multiple Azure services.

## Project Scope

This is a **learning project** intended to explore and understand the
RAG architecture. It is designed to run locally and does not require
Azure App Service deployment.

## Security Notes

-   Never commit API keys, passwords, connection strings, or other
    secrets.
-   Do not share screenshots or logs containing credential values.
-   If a key is exposed, regenerate it in the corresponding Azure
    resource.
-   Use the least-privileged credential that supports the operations
    required by the application.

## Acknowledgements

Built as a practical exploration of Generative AI and
Retrieval-Augmented Generation using ASP.NET Core and Microsoft Azure AI
services.
