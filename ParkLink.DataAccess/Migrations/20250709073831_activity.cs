using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ParkLink.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class activity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Checks_AppUsers_UserId",
                table: "Checks");

            migrationBuilder.AlterColumn<int>(
                name: "Mood",
                table: "Checks",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateTable(
                name: "Activities",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    StartTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Participants = table.Column<int>(type: "int", nullable: false),
                    MaxParticipants = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    ParkId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Activities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Activities_AppUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AppUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Activities_Parks_ParkId",
                        column: x => x.ParkId,
                        principalTable: "Parks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Activities",
                columns: new[] { "Id", "CreatedAt", "Description", "EndTime", "MaxParticipants", "ParkId", "Participants", "StartTime", "Title", "UserId" },
                values: new object[] { 1, new DateTime(2025, 6, 20, 17, 0, 0, 0, DateTimeKind.Unspecified), "大家好", new DateTime(2025, 6, 27, 17, 0, 0, 0, DateTimeKind.Unspecified), 10, 1, 1, new DateTime(2025, 6, 7, 17, 0, 0, 0, DateTimeKind.Unspecified), "你好", 1 });

            migrationBuilder.UpdateData(
                table: "Checks",
                keyColumn: "Id",
                keyValue: 1,
                column: "Mood",
                value: 1);

            migrationBuilder.CreateIndex(
                name: "IX_Activities_ParkId",
                table: "Activities",
                column: "ParkId");

            migrationBuilder.CreateIndex(
                name: "IX_Activities_UserId",
                table: "Activities",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Checks_AppUsers_UserId",
                table: "Checks",
                column: "UserId",
                principalTable: "AppUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Checks_AppUsers_UserId",
                table: "Checks");

            migrationBuilder.DropTable(
                name: "Activities");

            migrationBuilder.AlterColumn<string>(
                name: "Mood",
                table: "Checks",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.UpdateData(
                table: "Checks",
                keyColumn: "Id",
                keyValue: 1,
                column: "Mood",
                value: "開心");

            migrationBuilder.AddForeignKey(
                name: "FK_Checks_AppUsers_UserId",
                table: "Checks",
                column: "UserId",
                principalTable: "AppUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
