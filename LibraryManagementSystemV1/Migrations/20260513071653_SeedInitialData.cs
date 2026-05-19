using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace LibraryManagementSystemV1.Migrations
{
    /// <inheritdoc />
    public partial class SeedInitialData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Authors",
                columns: new[] { "AuthorId", "Bio", "FirstName", "LastName" },
                values: new object[,]
                {
                    { 1, "A prolific writer of science fiction and popular science books.", "Isaac", "Asimov" },
                    { 2, "The world's first computer programmer.", "Ada", "Lovelace" }
                });

            migrationBuilder.InsertData(
                table: "BookInventories",
                columns: new[] { "InventoryId", "BookId", "StockQuantity", "WarehouseLocation" },
                values: new object[,]
                {
                    { 1, 1, 50, "Aisle 4, Shelf B" },
                    { 2, 2, 12, "Aisle 1, Shelf A" }
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "CategoryName" },
                values: new object[,]
                {
                    { 1, "Science Fiction" },
                    { 2, "Technology" },
                    { 3, "Philosophy" }
                });

            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "BookId", "AuthorId", "CategoryId", "ISBN", "Price", "PublishDate", "Title" },
                values: new object[,]
                {
                    { 1, 1, 1, "978-0553293357", 15.99m, new DateOnly(1, 1, 1), "Foundation" },
                    { 2, 2, 2, "978-1234567890", 25.50m, new DateOnly(1, 1, 1), "The Analytical Engine" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "BookInventories",
                keyColumn: "InventoryId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "BookInventories",
                keyColumn: "InventoryId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Authors",
                keyColumn: "AuthorId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Authors",
                keyColumn: "AuthorId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 2);
        }
    }
}
