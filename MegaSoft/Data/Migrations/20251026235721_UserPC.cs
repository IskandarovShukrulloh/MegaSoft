using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MegaSoft.Migrations
{
    /// <inheritdoc />
    public partial class UserPC : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PcBuilders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    UserId = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    TotalPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CPUId = table.Column<int>(type: "int", nullable: false),
                    MotherboardId = table.Column<int>(type: "int", nullable: false),
                    GPUId = table.Column<int>(type: "int", nullable: false),
                    RAMId = table.Column<int>(type: "int", nullable: false),
                    StorageId = table.Column<int>(type: "int", nullable: false),
                    CaseBlockId = table.Column<int>(type: "int", nullable: false),
                    MonitorId = table.Column<int>(type: "int", nullable: false),
                    KeyboardId = table.Column<int>(type: "int", nullable: false),
                    MouseId = table.Column<int>(type: "int", nullable: false),
                    MousepadId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PcBuilders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PcBuilders_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PcBuilders_CPUs_CPUId",
                        column: x => x.CPUId,
                        principalTable: "CPUs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PcBuilders_CaseBlock_CaseBlockId",
                        column: x => x.CaseBlockId,
                        principalTable: "CaseBlock",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PcBuilders_GPU_GPUId",
                        column: x => x.GPUId,
                        principalTable: "GPU",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PcBuilders_Keyboard_KeyboardId",
                        column: x => x.KeyboardId,
                        principalTable: "Keyboard",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PcBuilders_Monitor_MonitorId",
                        column: x => x.MonitorId,
                        principalTable: "Monitor",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PcBuilders_Motherboard_MotherboardId",
                        column: x => x.MotherboardId,
                        principalTable: "Motherboard",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PcBuilders_Mouse_MouseId",
                        column: x => x.MouseId,
                        principalTable: "Mouse",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PcBuilders_Mousepad_MousepadId",
                        column: x => x.MousepadId,
                        principalTable: "Mousepad",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PcBuilders_Storage_StorageId",
                        column: x => x.StorageId,
                        principalTable: "Storage",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_PcBuilders_CaseBlockId",
                table: "PcBuilders",
                column: "CaseBlockId");

            migrationBuilder.CreateIndex(
                name: "IX_PcBuilders_CPUId",
                table: "PcBuilders",
                column: "CPUId");

            migrationBuilder.CreateIndex(
                name: "IX_PcBuilders_GPUId",
                table: "PcBuilders",
                column: "GPUId");

            migrationBuilder.CreateIndex(
                name: "IX_PcBuilders_KeyboardId",
                table: "PcBuilders",
                column: "KeyboardId");

            migrationBuilder.CreateIndex(
                name: "IX_PcBuilders_MonitorId",
                table: "PcBuilders",
                column: "MonitorId");

            migrationBuilder.CreateIndex(
                name: "IX_PcBuilders_MotherboardId",
                table: "PcBuilders",
                column: "MotherboardId");

            migrationBuilder.CreateIndex(
                name: "IX_PcBuilders_MouseId",
                table: "PcBuilders",
                column: "MouseId");

            migrationBuilder.CreateIndex(
                name: "IX_PcBuilders_MousepadId",
                table: "PcBuilders",
                column: "MousepadId");

            migrationBuilder.CreateIndex(
                name: "IX_PcBuilders_StorageId",
                table: "PcBuilders",
                column: "StorageId");

            migrationBuilder.CreateIndex(
                name: "IX_PcBuilders_UserId",
                table: "PcBuilders",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PcBuilders");
        }
    }
}
