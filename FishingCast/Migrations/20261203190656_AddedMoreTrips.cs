using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FishingCast.Migrations
{
    /// <inheritdoc />
    public partial class AddedMoreTrips : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "FishingTrips",
                columns: new[] { "Id", "LakeName", "Location", "Notes", "TargetSpecies", "TripDate" },
                values: new object[,]
                {
                    { 106, "Lake Erie", "Erie, PA", "Trolling with crankbaits.", "Walleye", new DateTime(2026, 12, 5, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 107, "Lake Okeechobee", "Okeechobee, FL", "Fishing around vegetation using frogs.", "Largemouth Bass", new DateTime(2026, 12, 6, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 108, "Lake Norman", "Mooresville, NC", "Fishing near docks with soft plastics.", "Spotted Bass", new DateTime(2026, 12, 7, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 109, "Kentucky Lake", "Benton, KY", "Using live minnows and small jigs.", "Crappie", new DateTime(2026, 12, 8, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 110, "Lake Guntersville", "Guntersville, AL", "Casting spinnerbaits near grass beds.", "Largemouth Bass", new DateTime(2026, 12, 4, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 111, "Lake Champlain", "Burlington, VT", "Using spoons and large swimbaits.", "Northern Pike", new DateTime(2026, 12, 5, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "FishingTrips",
                keyColumn: "Id",
                keyValue: 106);

            migrationBuilder.DeleteData(
                table: "FishingTrips",
                keyColumn: "Id",
                keyValue: 107);

            migrationBuilder.DeleteData(
                table: "FishingTrips",
                keyColumn: "Id",
                keyValue: 108);

            migrationBuilder.DeleteData(
                table: "FishingTrips",
                keyColumn: "Id",
                keyValue: 109);

            migrationBuilder.DeleteData(
                table: "FishingTrips",
                keyColumn: "Id",
                keyValue: 110);

            migrationBuilder.DeleteData(
                table: "FishingTrips",
                keyColumn: "Id",
                keyValue: 111);
        }
    }
}
