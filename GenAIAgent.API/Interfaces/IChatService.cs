namespace GenAIAgent.API.Interfaces;

public interface IChatService
{
    Task<string> GetResponseAsync(string prompt);
    Task<string> GetResponseWithOptionsAsync(string prompt, CancellationToken cancellationToken);
}
