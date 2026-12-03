using GenAIAgent.API.Interfaces;
using OpenAI;
using OpenAI.Chat;

namespace GenAIAgent.API.Services;

public sealed class ChatService : IChatService
{
    private readonly OpenAIClient _openAIClient;
    private readonly string _model;
    private readonly IOpenAIService _openAIService;

    public ChatService(IOpenAIService openAIService)
    {
        _openAIService = openAIService;
        _openAIClient = _openAIService.GetOpenAIClient();
        _model = _openAIService.GetOpenAIChat();
    }

    public async Task<string> GetResponseAsync(string prompt)
    {
        var chatClient = _openAIClient.GetChatClient(_model);
        var response = await chatClient.CompleteChatAsync(prompt);

        return response.Value.Content[^1].Text ?? "No response for OpenAI";
    }

    public async Task<string> GetResponseWithOptionsAsync(string prompt, CancellationToken cancellationToken)
    {
        var chatClient = _openAIClient.GetChatClient(_model);

        var messages = new List<ChatMessage> { new UserChatMessage(prompt) };

        var options = new ChatCompletionOptions
        {
            Temperature = 0.4f, // Quanto menor o valor, mais assertivo e a resposta da AI
            MaxOutputTokenCount = 200 // Limitação de token de resposta, para não gastar muitos creditos com a AI
        };

        var response = await chatClient.CompleteChatAsync(messages, options, cancellationToken);

        return response.Value.Content[^1].Text ?? "No response for OpenAI";
    }
}
