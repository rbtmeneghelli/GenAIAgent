using OpenAI;

namespace GenAIAgent.API.Interfaces;

public interface IOpenAIService
{
    OpenAIClient GetOpenAIClient();

    string GetOpenAIChat();
    string GetOpenAIImage();
    string GetOpenAIRecipe();
    string GetOpenAIAudio();

    string GetOpenDeepSeekAIChat();
    string GetOpenDeepSeekAImage();
    string GetOpenDeepSeekAIRecipe();
    string GetOpenOpenDeepSeekAIAudio();
}
