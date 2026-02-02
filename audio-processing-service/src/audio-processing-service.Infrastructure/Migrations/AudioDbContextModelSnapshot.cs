using System;
using audio_processing_service.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;

#nullable disable

namespace audio_processing_service.Infrastructure.Migrations;

[DbContext(typeof(AudioDbContext))]
public partial class AudioDbContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder)
    {
        modelBuilder
            .HasAnnotation("ProductVersion", "8.0.0");

        modelBuilder.Entity("audio_processing_service.Domain.Entities.AudioFile", b =>
        {
            b.Property<Guid>("Id")
                .HasColumnType("uuid")
                .HasColumnName("id");

            b.Property<string>("FileUrl")
                .IsRequired()
                .HasColumnType("text")
                .HasColumnName("file_url");

            b.Property<long>("FileSize")
                .HasColumnType("bigint")
                .HasColumnName("file_size");

            b.Property<string>("MimeType")
                .IsRequired()
                .HasColumnType("text")
                .HasColumnName("mime_type");

            b.Property<string>("Language")
                .HasMaxLength(10)
                .HasColumnType("character varying(10)")
                .HasColumnName("language");

            b.Property<string>("OriginalFilename")
                .IsRequired()
                .HasColumnType("text")
                .HasColumnName("original_filename");

            b.Property<string>("Summary")
                .IsRequired()
                .HasColumnType("text")
                .HasColumnName("summary");

            b.Property<string>("StoredFilename")
                .IsRequired()
                .HasColumnType("text")
                .HasColumnName("stored_filename");

            b.Property<string>("Transcription")
                .IsRequired()
                .HasColumnType("text")
                .HasColumnName("transcription");

            b.Property<DateTimeOffset>("UploadedAt")
                .HasColumnType("timestamp with time zone")
                .HasColumnName("uploaded_at")
                .HasDefaultValueSql("now()");

            b.Property<string>("UserId")
                .HasColumnType("text")
                .HasColumnName("user_id");

            b.HasKey("Id");

            b.ToTable("audio_files");
        });
    }
}
