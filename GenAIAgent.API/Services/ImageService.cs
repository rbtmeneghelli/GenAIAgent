using GenAIAgent.API.Interfaces;
using OpenAI;
using OpenAI.Images;

namespace GenAIAgent.API.Services;

public sealed class ImageService : IImageService
{
    private readonly OpenAIClient _openAIClient;
    private readonly string _model;
    private readonly IOpenAIService _openAIService;

    private GeneratedImageSize GetSize(int height, int width)
    {
        return (height, width) switch
        {
            (256, 256) => GeneratedImageSize.W256xH256,
            (512, 512) => GeneratedImageSize.W512xH512,
            (1024, 1024) => GeneratedImageSize.W1024xH1024,
            _ => GeneratedImageSize.W1024xH1024
        };
    }

    public ImageService(IOpenAIService openAIService)
    {
        _openAIService = openAIService;
        _openAIClient = _openAIService.GetOpenAIClient();
        _model = _openAIService.GetOpenAIImage();
    }

    public async Task<IEnumerable<string>> GenerateImage(string prompt, string quality = "hd", int n = 1, int height = 1024, int width = 1024, CancellationToken cancellationToken = default)
    {
        var imageClient = _openAIClient.GetImageClient(_model);

        var options = new ImageGenerationOptions
        {
            Quality = quality.Equals("hd", StringComparison.OrdinalIgnoreCase) ? GeneratedImageQuality.High : GeneratedImageQuality.Standard,
            Size = GetSize(height, width),
        };

        var response = await imageClient.GenerateImagesAsync(prompt, n, options, cancellationToken);
        return response.Value.Select(result => result.ImageUri.ToString());
    }
}
