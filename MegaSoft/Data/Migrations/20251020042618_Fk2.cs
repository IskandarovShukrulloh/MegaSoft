using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MegaSoft.Migrations
{
    /// <inheritdoc />
    public partial class Fk2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ProducerName",
                table: "GPU");

            migrationBuilder.AddColumn<int>(
                name: "ProducerId",
                table: "GPU",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_GPU_ProducerId",
                table: "GPU",
                column: "ProducerId");

            migrationBuilder.AddForeignKey(
                name: "FK_GPU_Producers_ProducerId",
                table: "GPU",
                column: "ProducerId",
                principalTable: "Producers",
                principalColumn: "ProducerId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_GPU_Producers_ProducerId",
                table: "GPU");

            migrationBuilder.DropIndex(
                name: "IX_GPU_ProducerId",
                table: "GPU");

            migrationBuilder.DropColumn(
                name: "ProducerId",
                table: "GPU");

            migrationBuilder.AddColumn<string>(
                name: "ProducerName",
                table: "GPU",
                type: "varchar(150)",
                maxLength: 150,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");
        }
    }
}
