using RAGChatbot.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// Validate required configuration at startup
try
{
    builder.Services.AddAzureOpenAIValidation(builder.Configuration);
    builder.Services.AddAzureAISearchValidation(builder.Configuration);
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"CONFIGURATION ERROR: {ex.Message}");
    throw;
}

// Calls Microsoft Foundry deployment-based Azure OpenAI REST routes:
// /openai/deployments/{deployment}/embeddings
// /openai/deployments/{deployment}/chat/completions
builder.Services.AddHttpClient<FoundryInferenceClient>();

builder.Services.AddScoped<IEmbeddingService, EmbeddingService>();
builder.Services.AddScoped<IAzureSearchService, AzureSearchService>();
builder.Services.AddScoped<IRagChatService, RagChatService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Chat/Error");
    app.UseHsts();
}
else
{
    app.UseDeveloperExceptionPage();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Chat}/{action=Index}/{id?}");

app.Run();
