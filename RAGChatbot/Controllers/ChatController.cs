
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
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing chat question.");

            model.ErrorMessage =
                "Sorry, something went wrong while processing your question. Please try again.";

            return View(model);
        }
    }
}
