using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Survey_Basket.API.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RenameStaetsAtToStartsAt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "StaetsAt",
                table: "Polls",
                newName: "StartsAt");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "StartsAt",
                table: "Polls",
                newName: "StaetsAt");
        }
    }
}
