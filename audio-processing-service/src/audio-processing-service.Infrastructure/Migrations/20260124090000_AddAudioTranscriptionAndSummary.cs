using audio_processing_service.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace audio_processing_service.Infrastructure.Migrations;

[DbContext(typeof(AudioDbContext))]
[Migration("20260124090000_AddAudioTranscriptionAndSummary")]
public partial class AddAudioTranscriptionAndSummary : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "summary",
            table: "audio_files",
            type: "character varying(50)",
            maxLength: 50,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "transcription",
            table: "audio_files",
            type: "text",
            nullable: false,
            defaultValue: "");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "summary",
            table: "audio_files");

        migrationBuilder.DropColumn(
            name: "transcription",
            table: "audio_files");
    }
}
