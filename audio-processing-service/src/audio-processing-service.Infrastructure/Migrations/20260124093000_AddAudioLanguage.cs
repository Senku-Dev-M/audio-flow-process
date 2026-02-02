using audio_processing_service.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace audio_processing_service.Infrastructure.Migrations;

[DbContext(typeof(AudioDbContext))]
[Migration("20260124093000_AddAudioLanguage")]
public partial class AddAudioLanguage : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "language",
            table: "audio_files",
            type: "character varying(10)",
            maxLength: 10,
            nullable: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "language",
            table: "audio_files");
    }
}
