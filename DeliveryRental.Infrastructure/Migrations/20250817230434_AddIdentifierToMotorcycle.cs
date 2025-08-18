using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DeliveryRental.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddIdentifierToMotorcycle : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Identifier",
                table: "motorcycles",
                type: "text",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Identifier",
                table: "motorcycles");
        }
    }
}
