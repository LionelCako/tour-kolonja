using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Activity.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class iterneraries : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsItenerary",
                table: "ActivityIncludes",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsItenerary",
                table: "ActivityIncludes");
        }
    }
}
