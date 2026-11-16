using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DiskPulse.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "StorageNodes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: true),
                    Type = table.Column<int>(type: "INTEGER", nullable: false),
                    FullPath = table.Column<string>(type: "TEXT", nullable: false),
                    CurrentSizeBytes = table.Column<long>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StorageNodes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SizeHistories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    SizeBytes = table.Column<long>(type: "INTEGER", nullable: false),
                    StorageNodeId = table.Column<int>(type: "INTEGER", nullable: false),
                    RecordedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SizeHistories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SizeHistories_StorageNodes_StorageNodeId",
                        column: x => x.StorageNodeId,
                        principalTable: "StorageNodes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SizeHistories_StorageNodeId",
                table: "SizeHistories",
                column: "StorageNodeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SizeHistories");

            migrationBuilder.DropTable(
                name: "StorageNodes");
        }
    }
}
