using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MegaSoft.Migrations
{
    /// <inheritdoc />
    public partial class Fk : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_CPU",
                table: "CPU");

            migrationBuilder.DropColumn(
                name: "ProducerName",
                table: "CPU");

            migrationBuilder.RenameTable(
                name: "CPU",
                newName: "CPUs");

            migrationBuilder.AddColumn<int>(
                name: "ProducerId",
                table: "CPUs",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddPrimaryKey(
                name: "PK_CPUs",
                table: "CPUs",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "Producers",
                columns: table => new
                {
                    ProducerId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ProducerName = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Producers", x => x.ProducerId);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_CPUs_ProducerId",
                table: "CPUs",
                column: "ProducerId");

            migrationBuilder.AddForeignKey(
                name: "FK_CPUs_Producers_ProducerId",
                table: "CPUs",
                column: "ProducerId",
                principalTable: "Producers",
                principalColumn: "ProducerId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CPUs_Producers_ProducerId",
                table: "CPUs");

            migrationBuilder.DropTable(
                name: "Producers");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CPUs",
                table: "CPUs");

            migrationBuilder.DropIndex(
                name: "IX_CPUs_ProducerId",
                table: "CPUs");

            migrationBuilder.DropColumn(
                name: "ProducerId",
                table: "CPUs");

            migrationBuilder.RenameTable(
                name: "CPUs",
                newName: "CPU");

            migrationBuilder.AddColumn<string>(
                name: "ProducerName",
                table: "CPU",
                type: "varchar(150)",
                maxLength: 150,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CPU",
                table: "CPU",
                column: "Id");
        }
    }
}
