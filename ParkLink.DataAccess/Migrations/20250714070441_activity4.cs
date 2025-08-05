using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ParkLink.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class activity4 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Iamge",
                table: "Checks",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "Checks",
                keyColumn: "Id",
                keyValue: 1,
                column: "Iamge",
                value: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Iamge",
                table: "Checks");
        }
    }
}
