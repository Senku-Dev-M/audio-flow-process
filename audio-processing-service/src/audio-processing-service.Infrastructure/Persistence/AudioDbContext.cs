namespace audio_processing_service.Infrastructure.Persistence;

using audio_processing_service.Domain.Entities;
using Microsoft.EntityFrameworkCore;

public sealed class AudioDbContext : DbContext
{
    public AudioDbContext(DbContextOptions<AudioDbContext> options)
        : base(options)
    {
    }

    public DbSet<AudioFile> AudioFiles => Set<AudioFile>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var audioFile = modelBuilder.Entity<AudioFile>();

        audioFile.ToTable("audio_files");
        audioFile.HasKey(x => x.Id);
        audioFile.Property(x => x.Id).HasColumnName("id");
        audioFile.Property(x => x.UserId).HasColumnName("user_id");
        audioFile.Property(x => x.OriginalFilename).HasColumnName("original_filename");
        audioFile.Property(x => x.StoredFilename).HasColumnName("stored_filename");
        audioFile.Property(x => x.MimeType).HasColumnName("mime_type");
        audioFile.Property(x => x.FileSize).HasColumnName("file_size");
        audioFile.Property(x => x.FileUrl).HasColumnName("file_url");
        audioFile.Property(x => x.Transcription).HasColumnName("transcription");
        audioFile.Property(x => x.Summary)
            .HasColumnName("summary")
            .HasColumnType("text");
        audioFile.Property(x => x.Language)
            .HasColumnName("language")
            .HasMaxLength(10);
        audioFile.Property(x => x.UploadedAt)
            .HasColumnName("uploaded_at")
            .HasDefaultValueSql("now()");
    }
}
