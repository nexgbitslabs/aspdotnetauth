using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace aspdotnetauth.Migrations
{
    /// <inheritdoc />
    public partial class EditableProfileFirstName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FirstName",
                table: "EditableProfiles",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "LastName",
                table: "EditableProfiles",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FirstName",
                table: "EditableProfiles");

            migrationBuilder.DropColumn(
                name: "LastName",
                table: "EditableProfiles");
        }
    }
}
