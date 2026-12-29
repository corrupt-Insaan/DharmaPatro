using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DharmaPatro.Migrations
{
    /// <inheritdoc />
    public partial class AddNotificationIsSystem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsSystem",
                table: "Notifications",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsSystem",
                table: "Notifications");
        }
    }
}
