using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EventEaseVenueBooking.Migrations
{
    /// <inheritdoc />
    public partial class AddImageUrls : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "VenueId",
                table: "Event");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "VenueId",
                table: "Event",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
