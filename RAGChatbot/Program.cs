
using Azure;
using Azure.AI.OpenAI;
using RAGChatbot.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// Azure OpenAI client
builder.Services.AddSingleton(serviceProvider =>
{
    var configuration =
        serviceProvider.GetRequiredService<IConfiguration>();

    string endpoint =
        configuration["AzureOpenAI:Endpoint"]
        ?? throw new InvalidOperationException(
            "Azure OpenAI endpoint is missing.");

    string apiKey =
        configuration["AzureOpenAI:ApiKey"]
        ?? throw new InvalidOperationException(
            "Azure OpenAI API key is missing.");

    return new AzureOpenAIClient(
        new Uri(endpoint),
        new AzureKeyCredential(apiKey));
});

// Application services
builder.Services.AddSingleton<IEmbeddingService, EmbeddingService>();

builder.Services.AddScoped<IAzureSearchService, AzureSearchService>();

builder.Services.AddScoped<IRagChatService, RagChatService>();

var app = builder.Build();

Console.WriteLine(
    $"Search Endpoint: {!string.IsNullOrEmpty(builder.Configuration["AzureAISearch:Endpoint"])}");

Console.WriteLine(
    $"OpenAI Endpoint: {!string.IsNullOrEmpty(builder.Configuration["AzureOpenAI:Endpoint"])}");

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Chat}/{action=Index}/{id?}");

app.Run();
