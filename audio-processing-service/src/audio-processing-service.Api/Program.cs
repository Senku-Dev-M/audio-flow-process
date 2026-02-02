using audio_processing_service.Api.DependencyInjection;
using audio_processing_service.Api.Hosting;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddAudioProcessingService(builder.Configuration);

var app = builder.Build();

app.ApplyAudioProcessingMigrations();
app.UseAudioProcessingApi();

app.Run();
