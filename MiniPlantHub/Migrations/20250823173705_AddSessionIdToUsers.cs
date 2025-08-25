using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MiniPlantHub.Migrations
{
    /// <inheritdoc />
    public partial class AddSessionIdToUsers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "SessionId",
                table: "Users",
                type: "varchar(36)",
                maxLength: 36,
                nullable: true);
        
            // Thêm unique constraint nếu cần
            migrationBuilder.CreateIndex(
                name: "IX_Users_SessionId",
                table: "Users",
                column: "SessionId",
                unique: true,
                filter: "\"SessionId\" IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Users_SessionId",
                table: "Users");
            
            migrationBuilder.DropColumn(
                name: "SessionId",
                table: "Users");
        }
    }
}
