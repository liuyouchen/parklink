using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ParkLink.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class score : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Scores",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Cleanliness = table.Column<int>(type: "int", nullable: false),
                    Comfort = table.Column<int>(type: "int", nullable: false),
                    Aesthetic = table.Column<int>(type: "int", nullable: false),
                    Convenience = table.Column<int>(type: "int", nullable: false),
                    Safety = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    ParkId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Scores", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Scores_Parks_ParkId",
                        column: x => x.ParkId,
                        principalTable: "Parks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Scores_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Scores",
                columns: new[] { "Id", "Aesthetic", "Cleanliness", "Comfort", "Convenience", "CreatedAt", "ParkId", "Safety", "UserId" },
                values: new object[] { 1, 1, 1, 1, 1, new DateTime(2025, 6, 7, 17, 0, 0, 0, DateTimeKind.Unspecified), 1, 1, 1 });

            migrationBuilder.CreateIndex(
                name: "IX_Scores_ParkId",
                table: "Scores",
                column: "ParkId");

            migrationBuilder.CreateIndex(
                name: "IX_Scores_UserId",
                table: "Scores",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Scores");
        }
    }
}
