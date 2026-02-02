using System;
using audio_processing_service.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace audio_processing_service.Infrastructure.Migrations;

[DbContext(typeof(AudioDbContext))]
[Migration("20260109143000_InitialAudioFiles")]
public partial class InitialAudioFiles : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "audio_files",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                user_id = table.Column<string>(type: "text", nullable: true),
                original_filename = table.Column<string>(type: "text", nullable: false),
                stored_filename = table.Column<string>(type: "text", nullable: false),
                mime_type = table.Column<string>(type: "text", nullable: false),
                file_size = table.Column<long>(type: "bigint", nullable: false),
                file_url = table.Column<string>(type: "text", nullable: false),
                uploaded_at = table.Column<DateTimeOffset>(
                    type: "timestamp with time zone",
                    nullable: false,
                    defaultValueSql: "now()")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_audio_files", x => x.id);
            });
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "audio_files");
    }
}
