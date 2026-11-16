using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DiskPulse.Migrations
{
    /// <inheritdoc />
    public partial class SeedInitialData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "StorageNodes",
                columns: new[] { "Id", "CurrentSizeBytes", "FullPath", "Name", "Type" },
                values: new object[,]
                {
                    { 1, 1000000000L, "C:\\", "Disk C", 0 },
                    { 2, 2000000000L, "D:\\", "Disk D", 0 },
                    { 3, 500000000L, "C:\\Users\\User\\Desktop", "Desktop", 1 }
                });

            migrationBuilder.InsertData(
                table: "SizeHistories",
                columns: new[] { "Id", "RecordedAt", "SizeBytes", "StorageNodeId" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 11, 15, 19, 14, 49, 112, DateTimeKind.Local).AddTicks(167), 1000000000L, 1 },
                    { 2, new DateTime(2026, 11, 16, 19, 14, 49, 113, DateTimeKind.Local).AddTicks(6088), 1100000000L, 1 },
                    { 3, new DateTime(2026, 11, 15, 19, 14, 49, 113, DateTimeKind.Local).AddTicks(6107), 2000000000L, 2 },
                    { 4, new DateTime(2026, 11, 16, 19, 14, 49, 113, DateTimeKind.Local).AddTicks(6110), 2100000000L, 2 },
                    { 5, new DateTime(2026, 11, 15, 19, 14, 49, 113, DateTimeKind.Local).AddTicks(6111), 500000000L, 3 },
                    { 6, new DateTime(2026, 11, 16, 19, 14, 49, 113, DateTimeKind.Local).AddTicks(6113), 600000000L, 3 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "SizeHistories",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "SizeHistories",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "SizeHistories",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "SizeHistories",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "SizeHistories",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "SizeHistories",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "StorageNodes",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "StorageNodes",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "StorageNodes",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}
