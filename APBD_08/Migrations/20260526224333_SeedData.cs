using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace APBD_08.Migrations
{
    /// <inheritdoc />
    public partial class SeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "ComponentManufacturers",
                columns: new[] { "Id", "Abbreviation", "FoundationDate", "FullName" },
                values: new object[,]
                {
                    { 1, "Intel", new DateOnly(1968, 7, 18), "Intel Corporation" },
                    { 2, "NVIDIA", new DateOnly(1993, 4, 5), "NVIDIA Corporation" },
                    { 3, "Kingston", new DateOnly(1987, 10, 17), "Kingston Technology" },
                    { 4, "AMD", new DateOnly(1969, 5, 1), "Advanced Micro Devices, Inc" }
                });

            migrationBuilder.InsertData(
                table: "ComponentTypes",
                columns: new[] { "Id", "Abbreviation", "Name" },
                values: new object[,]
                {
                    { 1, "CPU", "Central Processing Unit" },
                    { 2, "GPU", "Graphics Processing Unit" },
                    { 3, "RAM", "Random Access Memory" }
                });

            migrationBuilder.InsertData(
                table: "PCs",
                columns: new[] { "Id", "CreatedAt", "Name", "Stock", "Warranty", "Weight" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 1, 10, 9, 0, 0, 0, DateTimeKind.Unspecified), "Gaming Is Cancelled Due To RAMpocalypse 9000", 7, 36, 5.5 },
                    { 2, new DateTime(2026, 3, 5, 14, 0, 0, 0, DateTimeKind.Unspecified), "Token Guzzler AI Pro Ultra Max 980Z", 2, 24, 12.0 },
                    { 3, new DateTime(2026, 4, 20, 11, 0, 0, 0, DateTimeKind.Unspecified), "Three-Random-Letters Tek 山寨 Turbo Mini", 15, 1, 0.75 }
                });

            migrationBuilder.InsertData(
                table: "Components",
                columns: new[] { "Code", "ComponentManufacturerId", "ComponentTypeId", "Description", "Name" },
                values: new object[,]
                {
                    { "CPU-I9-14K", 1, 1, "High-end desktop CPU", "Intel Core i9-14900K" },
                    { "CPU-N150-I", 1, 1, "Low-power mini PC CPU", "Intel N150" },
                    { "CPU-TR7970", 4, 1, "High-core-count workstation CPU", "AMD Threadripper 7970X" },
                    { "GPU-4060TI", 2, 2, "Mid-range gaming GPU", "NVIDIA RTX 4060 Ti" },
                    { "GPU-RTX490", 2, 2, "Flagship GPU, stolen from gamers", "NVIDIA RTX 4090" },
                    { "RAM-16DDR4", 3, 3, "Basic DDR4 module", "Kingston ValueRAM DDR4 16GB" },
                    { "RAM-256D5K", 3, 3, "64GB DDR5 module, hoarded in bulk", "Kingston Fury DDR5 64GB" },
                    { "RAM-8GDDR5", 3, 3, "Single DDR5 stick, all that's left", "Kingston Fury DDR5 8GB" }
                });

            migrationBuilder.InsertData(
                table: "PCComponents",
                columns: new[] { "ComponentCode", "PCId", "Amount" },
                values: new object[,]
                {
                    { "CPU-I9-14K", 1, 1 },
                    { "GPU-4060TI", 1, 1 },
                    { "RAM-8GDDR5", 1, 1 },
                    { "CPU-TR7970", 2, 2 },
                    { "GPU-RTX490", 2, 1 },
                    { "RAM-256D5K", 2, 4 },
                    { "CPU-N150-I", 3, 1 },
                    { "RAM-16DDR4", 3, 2 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "PCComponents",
                keyColumns: new[] { "ComponentCode", "PCId" },
                keyValues: new object[] { "CPU-I9-14K", 1 });

            migrationBuilder.DeleteData(
                table: "PCComponents",
                keyColumns: new[] { "ComponentCode", "PCId" },
                keyValues: new object[] { "GPU-4060TI", 1 });

            migrationBuilder.DeleteData(
                table: "PCComponents",
                keyColumns: new[] { "ComponentCode", "PCId" },
                keyValues: new object[] { "RAM-8GDDR5", 1 });

            migrationBuilder.DeleteData(
                table: "PCComponents",
                keyColumns: new[] { "ComponentCode", "PCId" },
                keyValues: new object[] { "CPU-TR7970", 2 });

            migrationBuilder.DeleteData(
                table: "PCComponents",
                keyColumns: new[] { "ComponentCode", "PCId" },
                keyValues: new object[] { "GPU-RTX490", 2 });

            migrationBuilder.DeleteData(
                table: "PCComponents",
                keyColumns: new[] { "ComponentCode", "PCId" },
                keyValues: new object[] { "RAM-256D5K", 2 });

            migrationBuilder.DeleteData(
                table: "PCComponents",
                keyColumns: new[] { "ComponentCode", "PCId" },
                keyValues: new object[] { "CPU-N150-I", 3 });

            migrationBuilder.DeleteData(
                table: "PCComponents",
                keyColumns: new[] { "ComponentCode", "PCId" },
                keyValues: new object[] { "RAM-16DDR4", 3 });

            migrationBuilder.DeleteData(
                table: "Components",
                keyColumn: "Code",
                keyValue: "CPU-I9-14K");

            migrationBuilder.DeleteData(
                table: "Components",
                keyColumn: "Code",
                keyValue: "CPU-N150-I");

            migrationBuilder.DeleteData(
                table: "Components",
                keyColumn: "Code",
                keyValue: "CPU-TR7970");

            migrationBuilder.DeleteData(
                table: "Components",
                keyColumn: "Code",
                keyValue: "GPU-4060TI");

            migrationBuilder.DeleteData(
                table: "Components",
                keyColumn: "Code",
                keyValue: "GPU-RTX490");

            migrationBuilder.DeleteData(
                table: "Components",
                keyColumn: "Code",
                keyValue: "RAM-16DDR4");

            migrationBuilder.DeleteData(
                table: "Components",
                keyColumn: "Code",
                keyValue: "RAM-256D5K");

            migrationBuilder.DeleteData(
                table: "Components",
                keyColumn: "Code",
                keyValue: "RAM-8GDDR5");

            migrationBuilder.DeleteData(
                table: "PCs",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "PCs",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "PCs",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "ComponentManufacturers",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "ComponentManufacturers",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "ComponentManufacturers",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "ComponentManufacturers",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "ComponentTypes",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "ComponentTypes",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "ComponentTypes",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}
