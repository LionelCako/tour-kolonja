using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Activity.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class activityreviewsaftertesting : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ActivityNecessities_ActivityId",
                table: "ActivityNecessities");

            migrationBuilder.CreateIndex(
                name: "IX_ActivityNecessities_ActivityId_Title",
                table: "ActivityNecessities",
                columns: new[] { "ActivityId", "Title" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ActivityNecessities_ActivityId_Title",
                table: "ActivityNecessities");

            migrationBuilder.CreateIndex(
                name: "IX_ActivityNecessities_ActivityId",
                table: "ActivityNecessities",
                column: "ActivityId");
        }
    }
}
