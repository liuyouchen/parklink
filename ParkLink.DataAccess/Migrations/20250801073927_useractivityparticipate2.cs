using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ParkLink.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class useractivityparticipate2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ActivityParticipants_AppUsers_AppUserId",
                table: "ActivityParticipants");

            migrationBuilder.DropIndex(
                name: "IX_ActivityParticipants_AppUserId",
                table: "ActivityParticipants");

            migrationBuilder.DropColumn(
                name: "AppUserId",
                table: "ActivityParticipants");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AppUserId",
                table: "ActivityParticipants",
                type: "int",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "ActivityParticipants",
                keyColumn: "Id",
                keyValue: 1,
                column: "AppUserId",
                value: null);

            migrationBuilder.CreateIndex(
                name: "IX_ActivityParticipants_AppUserId",
                table: "ActivityParticipants",
                column: "AppUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_ActivityParticipants_AppUsers_AppUserId",
                table: "ActivityParticipants",
                column: "AppUserId",
                principalTable: "AppUsers",
                principalColumn: "Id");
        }
    }
}
