using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DharmaPatro.Migrations
{
    /// <inheritdoc />
    public partial class ReviewTypesAndReplies : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Reviews_Pandits_PanditId",
                table: "Reviews");

            migrationBuilder.AlterColumn<int>(
                name: "PanditId",
                table: "Reviews",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<DateTime>(
                name: "RepliedAt",
                table: "Reviews",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RepliedById",
                table: "Reviews",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RepliedByName",
                table: "Reviews",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReplyText",
                table: "Reviews",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Type",
                table: "Reviews",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "Pandit");

            migrationBuilder.AddForeignKey(
                name: "FK_Reviews_Pandits_PanditId",
                table: "Reviews",
                column: "PanditId",
                principalTable: "Pandits",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Reviews_Pandits_PanditId",
                table: "Reviews");

            migrationBuilder.DropColumn(
                name: "RepliedAt",
                table: "Reviews");

            migrationBuilder.DropColumn(
                name: "RepliedById",
                table: "Reviews");

            migrationBuilder.DropColumn(
                name: "RepliedByName",
                table: "Reviews");

            migrationBuilder.DropColumn(
                name: "ReplyText",
                table: "Reviews");

            migrationBuilder.DropColumn(
                name: "Type",
                table: "Reviews");

            migrationBuilder.AlterColumn<int>(
                name: "PanditId",
                table: "Reviews",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Reviews_Pandits_PanditId",
                table: "Reviews",
                column: "PanditId",
                principalTable: "Pandits",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
