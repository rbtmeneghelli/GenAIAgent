namespace GenAIAgent.API.Interfaces;

public interface ITranscriptionService
{
    Task<string> TranscribeAudioAsync(IFormFile file, CancellationToken cancellationToken = default);
}
