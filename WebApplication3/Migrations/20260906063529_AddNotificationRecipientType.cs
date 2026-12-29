using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DharmaPatro.Migrations
{
    /// <inheritdoc />
    public partial class AddNotificationRecipientType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "RecipientType",
                table: "Notifications",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RecipientType",
                table: "Notifications");
        }
    }
}
