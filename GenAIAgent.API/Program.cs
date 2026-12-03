using GenAIAgent.API.Endpoints;
using GenAIAgent.API.Extensions;
using GenAIAgent.API.Interfaces;
using GenAIAgent.API.Services;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.AddOpenAI();
//builder.AddOpenDeepSeekAI();

builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document, context, _) =>
    {
        document.Info = new()
        {
            Title = "NET AI API",
            Version = "v1",
            Description = """
            this API provides AI-based features such as chat, image generation, recipe creation and audio transcription.
            """,
            Contact = new()
            {
                Name = "Roberto Meneghelli",
                Email = "roberto.mng.89@gmail.com",
                Url = new Uri("https://github.com/rbtmeneghelli?tab=repositories")
            },
            License = new()
            {
                Name = "Apache 2 License",
                Url = new Uri("https://github.com/rbtmeneghelli?tab=repositories")
            },
            TermsOfService = new Uri("https://github.com/rbtmeneghelli?tab=repositories")
        };
        return Task.CompletedTask;
    });
});

builder.Services
.AddSingleton<IOpenAIService, OpenAIService>()
.AddSingleton<IChatService, ChatService>()
.AddSingleton<IRecipeService, RecipeService>()
.AddSingleton<IImageService, ImageService>()
.AddSingleton<ITranscriptionService, TranscriptionService>();

builder.Services.AddAuthorization();
builder.Services.AddCors(options => options.AddDefaultPolicy(
    builder =>
    {
        builder
        .AllowAnyOrigin()
        .AllowAnyMethod()
        .AllowAnyHeader();
    }
));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(options =>
    {
        options.Title = "NET AI API";
        options.Theme = ScalarTheme.Default;
        options.DefaultHttpClient = new(ScalarTarget.Http, ScalarClient.Http11);
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapGenerateAskAiEndpoint();
app.MapGenerateRecipeAiEndpoint();
app.MapGenerateImageAiEndpoint();
app.MapGenerateTranscriptionAiEndpoint();

app.UseCors();

app.Run();