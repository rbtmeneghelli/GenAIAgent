using GenAIAgent.API.Endpoints;
using GenAIAgent.API.Extensions;
using GenAIAgent.API.Interfaces;
using GenAIAgent.API.Services;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.AddOpenAI();
builder.Services.AddOpenApi();
builder.Services.AddSingleton<IChatService, ChatService>();
builder.Services.AddSingleton<IRecipeService, RecipeService>();
builder.Services.AddSingleton<IImageService, ImageService>();
builder.Services.AddAuthorization();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapGenerateAskAiEndpoint();
app.MapGenerateRecipeAiEndpoint();
app.MapGenerateImageAiEndpoint();

app.Run();