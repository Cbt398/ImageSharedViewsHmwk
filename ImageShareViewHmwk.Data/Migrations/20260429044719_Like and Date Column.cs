using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ImageSharedViewHmwk.Data.Migrations
{
    /// <inheritdoc />
    public partial class LikeandDateColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Likes",
                table: "images",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UploadedDate",
                table: "images",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Likes",
                table: "images");

            migrationBuilder.DropColumn(
                name: "UploadedDate",
                table: "images");
        }
    }
}
