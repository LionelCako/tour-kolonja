using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Activity.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class iterneraryindex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ActivityIncludes_ActivityId_Title",
                table: "ActivityIncludes");

            migrationBuilder.CreateIndex(
                name: "IX_ActivityIncludes_ActivityId_Title_IsItenerary",
                table: "ActivityIncludes",
                columns: new[] { "ActivityId", "Title", "IsItenerary" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ActivityIncludes_ActivityId_Title_IsItenerary",
                table: "ActivityIncludes");

            migrationBuilder.CreateIndex(
                name: "IX_ActivityIncludes_ActivityId_Title",
                table: "ActivityIncludes",
                columns: new[] { "ActivityId", "Title" },
                unique: true);
        }
    }
}
