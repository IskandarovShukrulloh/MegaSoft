using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MegaSoft.Migrations
{
    /// <inheritdoc />
    public partial class HomePC : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
           migrationBuilder.CreateTable(
                name: "HomePc",
                columns: table => new
                {
                    PcId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ImagePath = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    PcStorage = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    KeyboardId = table.Column<int>(type: "int", nullable: false),
                    MouseId = table.Column<int>(type: "int", nullable: false),
                    MousepadId = table.Column<int>(type: "int", nullable: false),
                    MonitorId = table.Column<int>(type: "int", nullable: false),
                    CPUID = table.Column<int>(type: "int", nullable: false),
                    GPUID = table.Column<int>(type: "int", nullable: false),
                    CaseBlockId = table.Column<int>(type: "int", nullable: false),
                    MotherboardId = table.Column<int>(type: "int", nullable: false),
                    StorageId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HomePc", x => x.PcId);
                    table.ForeignKey(
                        name: "FK_HomePc_CPUs_CPUID",
                        column: x => x.CPUID,
                        principalTable: "CPUs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HomePc_CaseBlock_CaseBlockId",
                        column: x => x.CaseBlockId,
                        principalTable: "CaseBlock",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HomePc_GPU_GPUID",
                        column: x => x.GPUID,
                        principalTable: "GPU",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HomePc_Keyboard_KeyboardId",
                        column: x => x.KeyboardId,
                        principalTable: "Keyboard",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HomePc_Monitor_MonitorId",
                        column: x => x.MonitorId,
                        principalTable: "Monitor",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HomePc_Motherboard_MotherboardId",
                        column: x => x.MotherboardId,
                        principalTable: "Motherboard",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HomePc_Mouse_MouseId",
                        column: x => x.MouseId,
                        principalTable: "Mouse",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HomePc_Mousepad_MousepadId",
                        column: x => x.MousepadId,
                        principalTable: "Mousepad",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HomePc_Storage_StorageId",
                        column: x => x.StorageId,
                        principalTable: "Storage",
                        principalColumn: "Id");
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_HomePc_CaseBlockId",
                table: "HomePc",
                column: "CaseBlockId");

            migrationBuilder.CreateIndex(
                name: "IX_HomePc_CPUID",
                table: "HomePc",
                column: "CPUID");

            migrationBuilder.CreateIndex(
                name: "IX_HomePc_GPUID",
                table: "HomePc",
                column: "GPUID");

            migrationBuilder.CreateIndex(
                name: "IX_HomePc_KeyboardId",
                table: "HomePc",
                column: "KeyboardId");

            migrationBuilder.CreateIndex(
                name: "IX_HomePc_MonitorId",
                table: "HomePc",
                column: "MonitorId");

            migrationBuilder.CreateIndex(
                name: "IX_HomePc_MotherboardId",
                table: "HomePc",
                column: "MotherboardId");

            migrationBuilder.CreateIndex(
                name: "IX_HomePc_MouseId",
                table: "HomePc",
                column: "MouseId");

            migrationBuilder.CreateIndex(
                name: "IX_HomePc_MousepadId",
                table: "HomePc",
                column: "MousepadId");

            migrationBuilder.CreateIndex(
                name: "IX_HomePc_StorageId",
                table: "HomePc",
                column: "StorageId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HomePc");
        }
    }
}
