using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FishingCast.Migrations
{
    /// <inheritdoc />
    public partial class RemoveCoordinates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "FishingTrips",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LakeName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Location = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    TripDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TargetSpecies = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FishingTrips", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "FishingTrips",
                columns: new[] { "Id", "LakeName", "Location", "Notes", "TargetSpecies", "TripDate" },
                values: new object[,]
                {
                    { 101, "Cheat Lake", "Morgantown, WV", "Fishing from the boat.", "Largemouth Bass", new DateTime(2026, 12, 4, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 102, "Stonewall Jackson Lake", "Roanoke, WV", "Using large swimbaits.", "Muskie", new DateTime(2026, 12, 5, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 103, "Summersville Lake", "Summersville, WV", "Fishing near rocky shorelines.", "Smallmouth Bass", new DateTime(2026, 12, 6, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 104, "Tygart Lake", "Grafton, WV", "Using jerkbaits and minnows.", "Walleye", new DateTime(2026, 12, 7, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 105, "Monongahela River", "Fairmont, WV", "Fishing from the bank.", "Catfish", new DateTime(2026, 12, 8, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FishingTrips");
        }
    }
}
