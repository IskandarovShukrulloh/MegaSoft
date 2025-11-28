using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MegaSoft.Migrations
{
    /// <inheritdoc />
    public partial class SeedAllProducers : Migration
    {
        /// <inheritdoc />  
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.Sql("INSERT INTO Producers (ProducerId, ProducerName) VALUES (1, 'Samsung');");
            migrationBuilder.Sql("INSERT INTO Producers (ProducerId, ProducerName) VALUES (2, 'Nvidia');");
            migrationBuilder.Sql("INSERT INTO Producers (ProducerId, ProducerName) VALUES (3, 'Amd');");
            migrationBuilder.Sql("INSERT INTO Producers (ProducerId, ProducerName) VALUES (4, 'Intel');");
            migrationBuilder.Sql("INSERT INTO Producers (ProducerId, ProducerName) VALUES (5, 'AOC');");
            migrationBuilder.Sql("INSERT INTO Producers (ProducerId, ProducerName) VALUES (6, 'HP');");
            migrationBuilder.Sql("INSERT INTO Producers (ProducerId, ProducerName) VALUES (7, 'MSI');");
            migrationBuilder.Sql("INSERT INTO Producers (ProducerId, ProducerName) VALUES (8, 'GigaByte');");
            migrationBuilder.Sql("INSERT INTO Producers (ProducerId, ProducerName) VALUES (9, 'Acer');");
            migrationBuilder.Sql("INSERT INTO Producers (ProducerId, ProducerName) VALUES (10, 'Asus');");
            migrationBuilder.Sql("INSERT INTO Producers (ProducerId, ProducerName) VALUES (11, 'Lenovo');");
            migrationBuilder.Sql("INSERT INTO Producers (ProducerId, ProducerName) VALUES (12, 'Apple');");
            migrationBuilder.Sql("INSERT INTO Producers (ProducerId, ProducerName) VALUES (13, 'Dell');");
            migrationBuilder.Sql("INSERT INTO Producers (ProducerId, ProducerName) VALUES (14, 'LG');");
            migrationBuilder.Sql("INSERT INTO Producers (ProducerId, ProducerName) VALUES (15, 'Logitech');");
            migrationBuilder.Sql("INSERT INTO Producers (ProducerId, ProducerName) VALUES (16, 'Defender');");
            migrationBuilder.Sql("INSERT INTO Producers (ProducerId, ProducerName) VALUES (17, 'Redmi');");
            migrationBuilder.Sql("INSERT INTO Producers (ProducerId, ProducerName) VALUES (18, 'Huawei');");
            migrationBuilder.Sql("INSERT INTO Producers (ProducerId, ProducerName) VALUES (19, 'Canon');");
            migrationBuilder.Sql("INSERT INTO Producers (ProducerId, ProducerName) VALUES (20, 'Epson');");
            migrationBuilder.Sql("INSERT INTO Producers (ProducerId, ProducerName) VALUES (21, 'Razer');");
        }


        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // migrationBuilder.Sql("DELETE FROM Producers WHERE ProducerId = 1;");
            migrationBuilder.Sql("DELETE FROM Producers WHERE ProducerId = 2;");
            migrationBuilder.Sql("DELETE FROM Producers WHERE ProducerId = 3;");
            migrationBuilder.Sql("DELETE FROM Producers WHERE ProducerId = 4;");
            migrationBuilder.Sql("DELETE FROM Producers WHERE ProducerId = 5;");
            migrationBuilder.Sql("DELETE FROM Producers WHERE ProducerId = 6;");
            migrationBuilder.Sql("DELETE FROM Producers WHERE ProducerId = 7;");
            migrationBuilder.Sql("DELETE FROM Producers WHERE ProducerId = 8;");
            migrationBuilder.Sql("DELETE FROM Producers WHERE ProducerId = 9;");
            migrationBuilder.Sql("DELETE FROM Producers WHERE ProducerId = 10;");
            migrationBuilder.Sql("DELETE FROM Producers WHERE ProducerId = 11;");
            migrationBuilder.Sql("DELETE FROM Producers WHERE ProducerId = 12;");
            migrationBuilder.Sql("DELETE FROM Producers WHERE ProducerId = 13;");
            migrationBuilder.Sql("DELETE FROM Producers WHERE ProducerId = 14;");
            migrationBuilder.Sql("DELETE FROM Producers WHERE ProducerId = 15;");
            migrationBuilder.Sql("DELETE FROM Producers WHERE ProducerId = 16;");
            migrationBuilder.Sql("DELETE FROM Producers WHERE ProducerId = 17;");
            migrationBuilder.Sql("DELETE FROM Producers WHERE ProducerId = 18;");
            migrationBuilder.Sql("DELETE FROM Producers WHERE ProducerId = 19;");
            migrationBuilder.Sql("DELETE FROM Producers WHERE ProducerId = 20;");
            migrationBuilder.Sql("DELETE FROM Producers WHERE ProducerId = 21;");
        }

    }
}
