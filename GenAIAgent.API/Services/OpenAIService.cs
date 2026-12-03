using GenAIAgent.API.Interfaces;
using OpenAI;

namespace GenAIAgent.API.Services;

public sealed class OpenAIService : IOpenAIService
{
    private readonly OpenAIClient _openAIClient;
    private readonly IConfiguration _configuration;

    public OpenAIService(OpenAIClient openAIClient, IConfiguration configuration)
    {
        _openAIClient = openAIClient;
        _configuration = configuration;
    }

    public OpenAIClient GetOpenAIClient() => _openAIClient;

    public string GetOpenAIChat() => _configuration["OpenAi:ChatModel"] ?? "gpt-4o";
    public string GetOpenAIImage() => _configuration["OpenAi:ImageModel"] ?? "dall-e-3";
    public string GetOpenAIRecipe() => _configuration["OpenAi:ChatModel"] ?? "gpt-4o";
    public string GetOpenAIAudio() => _configuration["OpenAi:AudioModel"] ?? "whisper-1";


    public string GetOpenDeepSeekAIChat() => _configuration["OpenDeepSeekAi:ChatModel"] ?? "deepseek-chat";
    public string GetOpenDeepSeekAImage() => _configuration["OpenDeepSeekAi:ImageModel"] ?? "janus-pro";
    public string GetOpenDeepSeekAIRecipe() => _configuration["OpenDeepSeekAi:ChatModel"] ?? "gpt-4o";
    public string GetOpenOpenDeepSeekAIAudio() => _configuration["OpenDeepSeekAi:AudioModel"] ?? "whisper-1";
}
