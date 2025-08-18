using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DeliveryRental.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddExpectedEndDateToRentalContract : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "ExpectedEndDate",
                table: "rental_contracts",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ExpectedEndDate",
                table: "rental_contracts");
        }
    }
}
