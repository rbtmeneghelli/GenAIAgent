using GenAIAgent.API.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GenAIAgent.API.Endpoints;

public static class GenerateImageAiEndpoint
{
    public static void MapGenerateImageAiEndpoint(this IEndpointRouteBuilder app)
    {
        var groupRecipeAi = app.MapGroup("/api/GenerateImageAi").WithTags("GenerateImageAi");

        groupRecipeAi.MapGet("/", GetImageAsync)
        .WithName("ask-image")
        .Produces<string>(StatusCodes.Status200OK, contentType: "application/json")
        .Produces(StatusCodes.Status400BadRequest, responseType: typeof(string), contentType: "application/json");
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="iImageService"></param>
    /// <param name="prompt"></param>
    /// <param name="quality"></param>
    /// <param name="n"></param>
    /// <param name="height"></param>
    /// <param name="width"></param>
    /// <param name="cancellationToken"></param>
    /// <returns>
    /// Esse metodo retorna uma URL com a imagem
    /// </returns>
    private static async Task<IResult> GetImageAsync([FromServices] IImageService iImageService, [FromQuery] string prompt, [FromQuery] string quality = "hd", [FromQuery] int n = 1, [FromQuery] int height = 1024, [FromQuery] int width = 1024, CancellationToken cancellationToken = default)
    {
        IEnumerable<string> response = [];

        if (string.IsNullOrWhiteSpace(prompt))
            return Results.BadRequest("Prompt cannot be empty");

        else if (string.IsNullOrWhiteSpace(quality))
            return Results.BadRequest("Quality cannot be empty");

        response = await iImageService.GenerateImage(prompt, quality, n, height, width, cancellationToken);

        return Results.Ok(response);
    }
}
