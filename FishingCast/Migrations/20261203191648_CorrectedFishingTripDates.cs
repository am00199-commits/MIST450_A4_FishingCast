using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FishingCast.Migrations
{
    /// <inheritdoc />
    public partial class CorrectedFishingTripDates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "FishingTrips",
                keyColumn: "Id",
                keyValue: 106,
                column: "TripDate",
                value: new DateTime(2027, 6, 12, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "FishingTrips",
                keyColumn: "Id",
                keyValue: 107,
                column: "TripDate",
                value: new DateTime(2027, 2, 20, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "FishingTrips",
                keyColumn: "Id",
                keyValue: 108,
                column: "TripDate",
                value: new DateTime(2027, 4, 17, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "FishingTrips",
                keyColumn: "Id",
                keyValue: 109,
                column: "TripDate",
                value: new DateTime(2027, 5, 8, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "FishingTrips",
                keyColumn: "Id",
                keyValue: 110,
                column: "TripDate",
                value: new DateTime(2027, 3, 13, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "FishingTrips",
                keyColumn: "Id",
                keyValue: 111,
                column: "TripDate",
                value: new DateTime(2027, 7, 24, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "FishingTrips",
                keyColumn: "Id",
                keyValue: 106,
                column: "TripDate",
                value: new DateTime(2026, 12, 5, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "FishingTrips",
                keyColumn: "Id",
                keyValue: 107,
                column: "TripDate",
                value: new DateTime(2026, 12, 6, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "FishingTrips",
                keyColumn: "Id",
                keyValue: 108,
                column: "TripDate",
                value: new DateTime(2026, 12, 7, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "FishingTrips",
                keyColumn: "Id",
                keyValue: 109,
                column: "TripDate",
                value: new DateTime(2026, 12, 8, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "FishingTrips",
                keyColumn: "Id",
                keyValue: 110,
                column: "TripDate",
                value: new DateTime(2026, 12, 4, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "FishingTrips",
                keyColumn: "Id",
                keyValue: 111,
                column: "TripDate",
                value: new DateTime(2026, 12, 5, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }
    }
}
