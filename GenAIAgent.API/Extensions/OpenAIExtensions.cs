using OpenAI;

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
}