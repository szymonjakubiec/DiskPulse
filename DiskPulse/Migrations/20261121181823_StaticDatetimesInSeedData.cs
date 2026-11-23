using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DiskPulse.Migrations
{
    /// <inheritdoc />
    public partial class StaticDatetimesInSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "SizeHistories",
                keyColumn: "Id",
                keyValue: 1,
                column: "RecordedAt",
                value: new DateTime(2026, 11, 20, 18, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "SizeHistories",
                keyColumn: "Id",
                keyValue: 2,
                column: "RecordedAt",
                value: new DateTime(2026, 11, 21, 19, 15, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "SizeHistories",
                keyColumn: "Id",
                keyValue: 3,
                column: "RecordedAt",
                value: new DateTime(2026, 11, 20, 20, 10, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "SizeHistories",
                keyColumn: "Id",
                keyValue: 4,
                column: "RecordedAt",
                value: new DateTime(2026, 11, 21, 19, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "SizeHistories",
                keyColumn: "Id",
                keyValue: 5,
                column: "RecordedAt",
                value: new DateTime(2026, 11, 20, 15, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "SizeHistories",
                keyColumn: "Id",
                keyValue: 6,
                column: "RecordedAt",
                value: new DateTime(2026, 11, 21, 16, 0, 0, 0, DateTimeKind.Unspecified));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "SizeHistories",
                keyColumn: "Id",
                keyValue: 1,
                column: "RecordedAt",
                value: new DateTime(2026, 11, 15, 19, 14, 49, 112, DateTimeKind.Local).AddTicks(167));

            migrationBuilder.UpdateData(
                table: "SizeHistories",
                keyColumn: "Id",
                keyValue: 2,
                column: "RecordedAt",
                value: new DateTime(2026, 11, 16, 19, 14, 49, 113, DateTimeKind.Local).AddTicks(6088));

            migrationBuilder.UpdateData(
                table: "SizeHistories",
                keyColumn: "Id",
                keyValue: 3,
                column: "RecordedAt",
                value: new DateTime(2026, 11, 15, 19, 14, 49, 113, DateTimeKind.Local).AddTicks(6107));

            migrationBuilder.UpdateData(
                table: "SizeHistories",
                keyColumn: "Id",
                keyValue: 4,
                column: "RecordedAt",
                value: new DateTime(2026, 11, 16, 19, 14, 49, 113, DateTimeKind.Local).AddTicks(6110));

            migrationBuilder.UpdateData(
                table: "SizeHistories",
                keyColumn: "Id",
                keyValue: 5,
                column: "RecordedAt",
                value: new DateTime(2026, 11, 15, 19, 14, 49, 113, DateTimeKind.Local).AddTicks(6111));

            migrationBuilder.UpdateData(
                table: "SizeHistories",
                keyColumn: "Id",
                keyValue: 6,
                column: "RecordedAt",
                value: new DateTime(2026, 11, 16, 19, 14, 49, 113, DateTimeKind.Local).AddTicks(6113));
        }
    }
}
