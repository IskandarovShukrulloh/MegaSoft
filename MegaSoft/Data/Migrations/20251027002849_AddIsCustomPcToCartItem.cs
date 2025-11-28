using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MegaSoft.Migrations
{
    /// <inheritdoc />
    public partial class AddIsCustomPcToCartItem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsCustomPc",
                table: "CartItems",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsCustomPc",
                table: "CartItems");
        }
    }
}
