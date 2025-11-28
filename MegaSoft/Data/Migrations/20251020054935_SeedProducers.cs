using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MegaSoft.Migrations
{
    /// <inheritdoc />
    public partial class SeedProducers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                "INSERT INTO Producers (ProducerId, ProducerName) VALUES (1, 'Samsung');"
            );
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                "DELETE FROM Producers WHERE ProducerId = 1;"
            );
        }
    }
}
