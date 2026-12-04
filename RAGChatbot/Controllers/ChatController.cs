
using Microsoft.AspNetCore.Mvc;
using RAGChatbot.Models;
using RAGChatbot.Services;

namespace RAGChatbot.Controllers;

public class ChatController : Controller
{
    private readonly IRagChatService _ragChatService;
    private readonly ILogger<ChatController> _logger;

    public ChatController(
        IRagChatService ragChatService,
        ILogger<ChatController> logger)
    {
        _ragChatService = ragChatService;
        _logger = logger;
    }

    [HttpGet]
    public IActionResult Index()
    {
        return View(new ChatViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(ChatViewModel model)
    {
        if (string.IsNullOrWhiteSpace(model.Question))
        {
            model.ErrorMessage = "Please enter a question.";
            return View(model);
        }

        try
        {
            var result =
                await _ragChatService.GetAnswerAsync(model.Question);

            return View(result);
        }
        catch (HttpRequestException ex) when (ex.StatusCode == System.Net.HttpStatusCode.Unauthorized)
        {
            _logger.LogError(ex, "Authentication failed with Azure OpenAI service.");

            model.ErrorMessage =
                "Authentication error: Unable to connect to the AI service. This is typically caused by an invalid or missing API key. " +
                "Please ensure that your Azure OpenAI credentials are properly configured in user secrets. " +
                "Check that 'AzureOpenAI:ApiKey' and 'AzureOpenAI:Endpoint' are set correctly.";

            return View(model);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "HTTP request failed when processing chat question. Status: {StatusCode}", ex.StatusCode);

            model.ErrorMessage =
                $"Service error: Unable to reach the AI service ({ex.StatusCode}). Please try again later.";

            return View(model);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogError(ex, "Configuration error when processing chat question.");

            model.ErrorMessage =
                "Configuration error: The application is not properly configured. " +
                "Please ensure all required settings (AzureOpenAI:Endpoint, AzureOpenAI:ApiKey, etc.) are present.";

            return View(model);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing chat question.");

            model.ErrorMessage =
                "Sorry, something went wrong while processing your question. Please try again.";

            return View(model);
        }
    }
    [HttpGet]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View("Error");
    }
}
