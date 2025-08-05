using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ParkLink.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class postcreated : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "CreateAt",
                table: "Posts",
                newName: "CreatedAt");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "Posts",
                newName: "CreateAt");
        }
    }
}
