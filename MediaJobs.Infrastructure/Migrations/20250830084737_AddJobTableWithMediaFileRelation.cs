using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MediaJobs.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddJobTableWithMediaFileRelation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MediaFiles_Jobs_JobId",
                table: "MediaFiles");

            migrationBuilder.DropIndex(
                name: "IX_MediaFiles_JobId",
                table: "MediaFiles");

            migrationBuilder.DropColumn(
                name: "JobId",
                table: "MediaFiles");

            migrationBuilder.CreateIndex(
                name: "IX_Jobs_MediaFileId",
                table: "Jobs",
                column: "MediaFileId");

            migrationBuilder.AddForeignKey(
                name: "FK_Jobs_MediaFiles_MediaFileId",
                table: "Jobs",
                column: "MediaFileId",
                principalTable: "MediaFiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Jobs_MediaFiles_MediaFileId",
                table: "Jobs");

            migrationBuilder.DropIndex(
                name: "IX_Jobs_MediaFileId",
                table: "Jobs");

            migrationBuilder.AddColumn<Guid>(
                name: "JobId",
                table: "MediaFiles",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_MediaFiles_JobId",
                table: "MediaFiles",
                column: "JobId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_MediaFiles_Jobs_JobId",
                table: "MediaFiles",
                column: "JobId",
                principalTable: "Jobs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
