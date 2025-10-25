using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Digital_Notes_Manager.Migrations
{
    /// <inheritdoc />
    public partial class UpdateImageColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte[]>(
                name: "BackgroundImage",
                table: "Notes",
                type: "varbinary(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BackgroundImage",
                table: "Notes");
        }
    }
}
