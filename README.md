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

Example `appsettings.json` structure :


{
  "AzureOpenAI": {
    "Endpoint": "https://rag-chat-project-resource.services.ai.azure.com",
    "ChatDeployment": "gpt-5-mini",
    "EmbeddingDeployment": "text-embedding-3-small"
  },
  "AzureAISearch": {
    "Endpoint": "https://ragchat-search-2026.search.windows.net",
    "IndexName": "rag-1796210517117",
  }
}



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


## Acknowledgements

Built as a practical exploration of Generative AI and
Retrieval-Augmented Generation using ASP.NET Core and Microsoft Azure AI
services.
