using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DeliveryRental.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddRentalContractFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ExpectedEndDate",
                table: "rental_contracts");

            migrationBuilder.AddColumn<DateTime>(
                name: "ReturnDate",
                table: "rental_contracts",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "TotalCost",
                table: "rental_contracts",
                type: "numeric",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AlterColumn<string>(
                name: "CnhImagePath",
                table: "delivery_drivers",
                type: "character varying(256)",
                maxLength: 256,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(256)",
                oldMaxLength: 256);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ReturnDate",
                table: "rental_contracts");

            migrationBuilder.DropColumn(
                name: "TotalCost",
                table: "rental_contracts");

            migrationBuilder.AddColumn<DateTime>(
                name: "ExpectedEndDate",
                table: "rental_contracts",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AlterColumn<string>(
                name: "CnhImagePath",
                table: "delivery_drivers",
                type: "character varying(256)",
                maxLength: 256,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "character varying(256)",
                oldMaxLength: 256,
                oldNullable: true);
        }
    }
}
