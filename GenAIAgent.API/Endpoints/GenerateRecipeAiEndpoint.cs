using GenAIAgent.API.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GenAIAgent.API.Endpoints;

public static class GenerateRecipeAiEndpoint
{
    public static void MapGenerateRecipeAiEndpoint(this IEndpointRouteBuilder app)
    {
        var groupRecipeAi = app.MapGroup("/api/GenerateRecipeAi").WithTags("GenerateRecipeAi");

        groupRecipeAi.MapGet("/", GetRecipeAsync)
        .WithName("get-recipe")
        .Produces<string>(StatusCodes.Status200OK, contentType: "application/json")
        .Produces(StatusCodes.Status400BadRequest, responseType: typeof(string), contentType: "application/json");
    }

    private static async Task<IResult> GetRecipeAsync([FromServices] IRecipeService iRecipeService, [FromQuery] string ingredients, [FromQuery] string cuisine = "any", [FromQuery] string dietaryRestrictions = "none", CancellationToken cancellationToken = default)
    {
        string response = string.Empty;

        if (string.IsNullOrWhiteSpace(ingredients))
            return Results.BadRequest("Ingredients cannot be empty");

        else if (string.IsNullOrWhiteSpace(cuisine))
            return Results.BadRequest("Cuisine cannot be empty");

        else if (string.IsNullOrWhiteSpace(dietaryRestrictions))
            return Results.BadRequest("DietaryRestrictions cannot be empty");

        response = await iRecipeService.GetRecipeAsync(ingredients, cuisine, dietaryRestrictions, cancellationToken);

        return Results.Ok(response);
    }
}