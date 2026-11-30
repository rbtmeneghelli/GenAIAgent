using GenAIAgent.API.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GenAIAgent.API.Endpoints;

public static class GenerateAiEndpoint
{
    public static void MapGenerateAiEndpoint(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/GenerateAi").WithTags("GenerateAi");

        group.MapGet("/", GetAskAiAsync)
        .WithName("ask-ai")
        .Produces<string>(StatusCodes.Status200OK, contentType: "application/json")
        .Produces(StatusCodes.Status400BadRequest, responseType: typeof(string), contentType: "application/json");
    }

    private static async Task<IResult> GetAskAiAsync([FromServices] IChatService iChatService, [FromQuery] string prompt, [FromQuery]  bool withOptions = true, CancellationToken cancellationToken = default)
    {
        string response = string.Empty;

        if (string.IsNullOrWhiteSpace(prompt))
            return Results.BadRequest("Prompt cannot be empty");

        if (withOptions)
            response = await iChatService.GetResponseWithOptionsAsync(prompt, cancellationToken);
        else
            response = await iChatService.GetResponseAsync(prompt);

        return Results.Ok(response);
    }
}