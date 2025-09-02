using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MediaJobs.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class MakeMediaFileJobOneToOne : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Jobs_MediaFileId",
                table: "Jobs");

            migrationBuilder.CreateIndex(
                name: "IX_Jobs_MediaFileId",
                table: "Jobs",
                column: "MediaFileId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Jobs_MediaFileId",
                table: "Jobs");

            migrationBuilder.CreateIndex(
                name: "IX_Jobs_MediaFileId",
                table: "Jobs",
                column: "MediaFileId");
        }
    }
}
