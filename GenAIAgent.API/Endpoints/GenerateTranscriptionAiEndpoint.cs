using GenAIAgent.API.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GenAIAgent.API.Endpoints;

public static class GenerateTranscriptionAiEndpoint
{
    public static void MapGenerateTranscriptionAiEndpoint(this IEndpointRouteBuilder app)
    {
        var groupRecipeAi = app.MapGroup("/api/GenerateTranscriptionAi").WithTags("GenerateTranscriptionAi");

        groupRecipeAi.MapGet("/", GetTranscriptionAsync)
        .WithName("get-transcription")
        .Produces<string>(StatusCodes.Status200OK, contentType: "application/json")
        .Produces(StatusCodes.Status400BadRequest, responseType: typeof(string), contentType: "application/json");
    }

    private static async Task<IResult> GetTranscriptionAsync([FromServices] ITranscriptionService iTranscriptionService, [FromForm] IFormFile formFile, CancellationToken cancellationToken = default)
    {
        string response = string.Empty;

        response = await iTranscriptionService.TranscribeAudioAsync(formFile, cancellationToken);

        return Results.Ok(response);
    }
}