using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AuthServer.Persistence.MigrationsAppDb
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Stock = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "Description", "Name", "Price", "Stock" },
                values: new object[,]
                {
                    { new Guid("055dd9d9-4e34-4db0-9ee8-53521a4616e6"), "Product 2 Description", "Product 2", 2000, 20 },
                    { new Guid("08960db4-1cb8-4f24-b1f3-4afea52ce49e"), "Product 4 Description", "Product 4", 4000, 40 },
                    { new Guid("2399f562-d4d2-4a8f-97bc-d49d32321370"), "Product 1 Description", "Product 1", 1000, 10 },
                    { new Guid("72266071-c07a-4550-a554-b9e6f9507df5"), "Product 3 Description", "Product 3", 3000, 30 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Products");
        }
    }
}
