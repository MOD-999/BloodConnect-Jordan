using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BloodConnect_Jordan.Migrations
{
    /// <inheritdoc />
    public partial class RemoveNotesFromVolunteerRegistration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Notes",
                table: "VolunteerRegistrations");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Notes",
                table: "VolunteerRegistrations",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
