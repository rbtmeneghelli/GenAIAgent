using GenAIAgent.API.Interfaces;
using OpenAI;
using OpenAI.Chat;

namespace GenAIAgent.API.Services;

public sealed class RecipeService : IRecipeService
{
    private readonly OpenAIClient _openAIClient;
    private readonly string _model;
    private readonly IOpenAIService _openAIService;

    public RecipeService(IOpenAIService openAIService)
    {
        _openAIService = openAIService;
        _openAIClient = _openAIService.GetOpenAIClient();
        _model = _openAIService.GetOpenAIRecipe();
    }

    public async Task<string> GetRecipeAsync(
        string ingredients,
        string cuisine,
        string dietaryRestrictions,
        CancellationToken cancellationToken)
    {
        /* Aqui você diz como a AI vai atuar */
        var systemMessage = new SystemChatMessage("You are a professional chef that provides creative and easy-to-follow recipes.");

        /* Aqui é o nosso prompt de solicitação a AI */
        var userMessage = new UserChatMessage($"""
            I want to create a recipe using the following ingredientes: {ingredients}.
            this cuisine type I prefer is {cuisine}.
            Please consider the following dietary restrictions: {dietaryRestrictions}.
            Please provide me with a detailed recipe including title, list of ingredients, and cooking instructions
        """);

        var messages = new List<ChatMessage> { systemMessage, userMessage };

        var options = new ChatCompletionOptions
        {
            Temperature = 0.4f, // Quanto menor o valor, mais assertivo e a resposta da AI
            MaxOutputTokenCount = 500 // Limitação de token de resposta, para não gastar muitos creditos com a AI
        };

        var chatClient = _openAIClient.GetChatClient(_model);

        var response = await chatClient.CompleteChatAsync(messages, options, cancellationToken);

        return response.Value.Content[^1].Text ?? "No recipe generated";
    }
}
