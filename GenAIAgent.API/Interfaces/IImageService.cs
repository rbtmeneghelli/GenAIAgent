namespace GenAIAgent.API.Interfaces;

public interface IImageService
{
    public Task<IEnumerable<string>> GenerateImage(string prompt, string quality = "hd", int n = 1, int height = 1024, int width = 1024, CancellationToken cancellationToken = default);
}
