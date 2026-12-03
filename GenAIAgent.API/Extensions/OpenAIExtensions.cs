using OpenAI;
using System.ClientModel;

namespace GenAIAgent.API.Extensions;

internal static class OpenAIExtensions
{
    public static WebApplicationBuilder AddOpenAI(this WebApplicationBuilder builder)
    {
        var apiKey = Environment.GetEnvironmentVariable("OPEN_AI_API_KEY") ?? string.Empty;
        ArgumentException.ThrowIfNullOrWhiteSpace(apiKey, nameof(apiKey));

        var openAIClient = new OpenAIClient(apiKey);

        builder.Services.AddSingleton(openAIClient);
        return builder;
    }

    public static WebApplicationBuilder AddOpenDeepSeekAI(this WebApplicationBuilder builder)
    {
        var apiKey = Environment.GetEnvironmentVariable("DEEP_SEEK_API_KEY") ?? string.Empty;
        ArgumentException.ThrowIfNullOrWhiteSpace(apiKey, nameof(apiKey));

        var option = new OpenAIClientOptions
        {
            Endpoint = new Uri("https://api.deepseek.com")
        };

        var openAIClient = new OpenAIClient(new ApiKeyCredential(apiKey), option);

        builder.Services.AddSingleton(openAIClient);
        return builder;
    }
}