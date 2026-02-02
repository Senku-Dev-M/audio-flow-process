namespace audio_processing_service.Api.Hosting;

using audio_processing_service.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

public static class WebApplicationExtensions
{
    public static WebApplication ApplyAudioProcessingMigrations(this WebApplication app)
    {
        var migrationConnectionString = app.Configuration.GetConnectionString("AudioProcessingMigration")
            ?? app.Configuration.GetConnectionString("AudioProcessing");

        if (string.IsNullOrWhiteSpace(migrationConnectionString))
        {
            return app;
        }

        var migrationOptions = new DbContextOptionsBuilder<AudioDbContext>()
            .UseNpgsql(migrationConnectionString, npgsqlOptions =>
            {
                npgsqlOptions.CommandTimeout(180);
                npgsqlOptions.EnableRetryOnFailure(5, TimeSpan.FromSeconds(5), null);
            })
            .Options;

        using var migrationContext = new AudioDbContext(migrationOptions);
        migrationContext.Database.Migrate();

        return app;
    }

    public static WebApplication UseAudioProcessingApi(this WebApplication app)
    {
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseHttpsRedirection();
        app.UseAuthorization();
        app.MapControllers();

        return app;
    }
}
