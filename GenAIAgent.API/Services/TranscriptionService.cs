using GenAIAgent.API.Interfaces;
using OpenAI;
using OpenAI.Audio;

namespace GenAIAgent.API.Services;

public sealed class TranscriptionService : ITranscriptionService
{
    private readonly OpenAIClient _openAIClient;
    private readonly string _model;
    private readonly IOpenAIService _openAIService;

    public TranscriptionService(IOpenAIService openAIService)
    {
        _openAIService = openAIService;
        _openAIClient = _openAIService.GetOpenAIClient();
        _model = _openAIService.GetOpenAIAudio();
    }

    public async Task<string> TranscribeAudioAsync(IFormFile file, CancellationToken cancellationToken = default)
    {
        var tempFilePath = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.mp3");

        try
        {
            var stream = new FileStream(tempFilePath, FileMode.Create);
            await file.CopyToAsync(stream);
            stream.Close();

            var options = new AudioTranscriptionOptions
            {
                ResponseFormat = AudioTranscriptionFormat.Text,
                Language = "pt",
                Temperature = 0.0f
            };

            var audioClient = _openAIClient.GetAudioClient(_model);
            var response = await audioClient.TranscribeAudioAsync(tempFilePath, options);

            return response.Value.Text ?? "No transcription generated!";
        }
        catch (Exception ex)
        {
            return $"Error: {ex.Message}";
        }
        finally
        {
            if (File.Exists(tempFilePath))
            {
                File.Delete(tempFilePath);
            }
        }
    }
}