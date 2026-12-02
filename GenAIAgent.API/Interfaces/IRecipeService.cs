namespace GenAIAgent.API.Interfaces;

public interface IRecipeService
{
    public Task<string> GetRecipeAsync(string ingredients, string cuisine, string dietaryRestrictions, CancellationToken cancellationToken);
}
