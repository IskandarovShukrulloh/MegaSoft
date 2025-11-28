using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MegaSoft.Migrations
{
    /// <inheritdoc />
    public partial class FKfinal : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ProducerId",
                table: "Storage");

            migrationBuilder.DropColumn(
                name: "ProducerId",
                table: "Other");

            migrationBuilder.DropColumn(
                name: "ProducerId",
                table: "Mousepad");

            migrationBuilder.DropColumn(
                name: "ProducerId",
                table: "Mouse");

            migrationBuilder.DropColumn(
                name: "ProducerId",
                table: "Monitor");

            migrationBuilder.DropColumn(
                name: "ProducerId",
                table: "Keyboard");

            migrationBuilder.AddColumn<int>(
                name: "ProducerId",
                table: "Storage",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "ProducerId",
                table: "Other",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "ProducerId",
                table: "Mousepad",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "ProducerId",
                table: "Mouse",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "ProducerId",
                table: "Monitor",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "ProducerId",
                table: "Keyboard",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.CreateIndex(
                name: "IX_Storage_ProducerId_n",
                table: "Storage",
                column: "ProducerId");

            migrationBuilder.CreateIndex(
                name: "IX_Other_ProducerId_n",
                table: "Other",
                column: "ProducerId");

            migrationBuilder.CreateIndex(
                name: "IX_Mousepad_ProducerId_n",
                table: "Mousepad",
                column: "ProducerId");

            migrationBuilder.CreateIndex(
                name: "IX_Mouse_ProducerId_n",
                table: "Mouse",
                column: "ProducerId");

            migrationBuilder.CreateIndex(
                name: "IX_Monitor_ProducerId_n",
                table: "Monitor",
                column: "ProducerId");

            migrationBuilder.CreateIndex(
                name: "IX_Keyboard_ProducerId_n",
                table: "Keyboard",
                column: "ProducerId");

            migrationBuilder.AddForeignKey(
                name: "FK_Keyboard_Producers_ProducerId_n",
                table: "Keyboard",
                column: "ProducerId",
                principalTable: "Producers",
                principalColumn: "ProducerId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Monitor_Producers_ProducerId_n",
                table: "Monitor",
                column: "ProducerId",
                principalTable: "Producers",
                principalColumn: "ProducerId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Mouse_Producers_ProducerId_n",
                table: "Mouse",
                column: "ProducerId",
                principalTable: "Producers",
                principalColumn: "ProducerId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Mousepad_Producers_ProducerId_n",
                table: "Mousepad",
                column: "ProducerId",
                principalTable: "Producers",
                principalColumn: "ProducerId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Other_Producers_ProducerId_n",
                table: "Other",
                column: "ProducerId",
                principalTable: "Producers",
                principalColumn: "ProducerId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Storage_Producers_ProducerId_n",
                table: "Storage",
                column: "ProducerId",
                principalTable: "Producers",
                principalColumn: "ProducerId",
                onDelete: ReferentialAction.Restrict);
        }/// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Keyboard_Producers_ProducerId_n",
                table: "Keyboard");

            migrationBuilder.DropForeignKey(
                name: "FK_Monitor_Producers_ProducerId_n",
                table: "Monitor");

            migrationBuilder.DropForeignKey(
                name: "FK_Mouse_Producers_ProducerId_n",
                table: "Mouse");

            migrationBuilder.DropForeignKey(
                name: "FK_Mousepad_Producers_ProducerId_n",
                table: "Mousepad");

            migrationBuilder.DropForeignKey(
                name: "FK_Other_Producers_ProducerId_n",
                table: "Other");

            migrationBuilder.DropForeignKey(
                name: "FK_Storage_Producers_ProducerId_n",
                table: "Storage");

            migrationBuilder.DropIndex(
                name: "IX_Storage_ProducerId_n",
                table: "Storage");

            migrationBuilder.DropIndex(
                name: "IX_Other_ProducerId_n",
                table: "Other");

            migrationBuilder.DropIndex(
                name: "IX_Mousepad_ProducerId_n",
                table: "Mousepad");

            migrationBuilder.DropIndex(
                name: "IX_Mouse_ProducerId_n",
                table: "Mouse");

            migrationBuilder.DropIndex(
                name: "IX_Monitor_ProducerId_n",
                table: "Monitor");

            migrationBuilder.DropIndex(
                name: "IX_Keyboard_ProducerId_n",
                table: "Keyboard");

            migrationBuilder.DropColumn(
                name: "ProducerId",
                table: "Storage");

            migrationBuilder.DropColumn(
                name: "ProducerId",
                table: "Other");

            migrationBuilder.DropColumn(
                name: "ProducerId",
                table: "Mousepad");

            migrationBuilder.DropColumn(
                name: "ProducerId",
                table: "Mouse");

            migrationBuilder.DropColumn(
                name: "ProducerId",
                table: "Monitor");

            migrationBuilder.DropColumn(
                name: "ProducerId",
                table: "Keyboard");

            migrationBuilder.AddColumn<string>(
                name: "ProducerName",
                table: "Storage",
                type: "varchar(150)",
                maxLength: 150,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "ProducerName",
                table: "Other",
                type: "varchar(150)",
                maxLength: 150,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "ProducerName",
                table: "Mousepad",
                type: "varchar(150)",
                maxLength: 150,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "ProducerName",
                table: "Mouse",
                type: "varchar(150)",
                maxLength: 150,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "ProducerName",
                table: "Monitor",
                type: "varchar(150)",
                maxLength: 150,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "ProducerName",
                table: "Keyboard",
                type: "varchar(150)",
                maxLength: 150,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");
        }
    }
}
