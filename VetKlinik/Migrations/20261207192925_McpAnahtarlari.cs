using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VetKlinik.Migrations
{
    /// <inheritdoc />
    public partial class McpAnahtarlari : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "McpAnahtarlari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Ad = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    AnahtarHash = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    OnEk = table.Column<string>(type: "nvarchar(12)", maxLength: 12, nullable: false),
                    OlusturulmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SonKullanim = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IptalTarihi = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_McpAnahtarlari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_McpAnahtarlari_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_McpAnahtarlari_AnahtarHash",
                table: "McpAnahtarlari",
                column: "AnahtarHash",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_McpAnahtarlari_UserId",
                table: "McpAnahtarlari",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "McpAnahtarlari");
        }
    }
}
