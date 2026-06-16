using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Blood_Donation_System.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BloodInventories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BloodType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AvailableUnits = table.Column<int>(type: "int", nullable: false),
                    LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BloodInventories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "BloodRequests",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PatientName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BloodType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UnitsRequired = table.Column<int>(type: "int", nullable: false),
                    HospitalName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ContactNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RequestDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BloodRequests", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Donors",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Age = table.Column<int>(type: "int", nullable: false),
                    BloodType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ContactNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    City = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LastDonationDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsAvailable = table.Column<bool>(type: "bit", nullable: false),
                    RegistrationDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Donors", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "BloodInventories",
                columns: new[] { "Id", "AvailableUnits", "BloodType", "LastUpdated" },
                values: new object[,]
                {
                    { 1, 45, "A+", new DateTime(2026, 5, 10, 12, 21, 31, 165, DateTimeKind.Local).AddTicks(2052) },
                    { 2, 12, "A-", new DateTime(2026, 5, 10, 12, 21, 31, 165, DateTimeKind.Local).AddTicks(2067) },
                    { 3, 38, "B+", new DateTime(2026, 5, 10, 12, 21, 31, 165, DateTimeKind.Local).AddTicks(2069) },
                    { 4, 8, "B-", new DateTime(2026, 5, 10, 12, 21, 31, 165, DateTimeKind.Local).AddTicks(2070) },
                    { 5, 25, "AB+", new DateTime(2026, 5, 10, 12, 21, 31, 165, DateTimeKind.Local).AddTicks(2072) },
                    { 6, 5, "AB-", new DateTime(2026, 5, 10, 12, 21, 31, 165, DateTimeKind.Local).AddTicks(2073) },
                    { 7, 60, "O+", new DateTime(2026, 5, 10, 12, 21, 31, 165, DateTimeKind.Local).AddTicks(2075) },
                    { 8, 3, "O-", new DateTime(2026, 5, 10, 12, 21, 31, 165, DateTimeKind.Local).AddTicks(2076) }
                });

            migrationBuilder.InsertData(
                table: "Donors",
                columns: new[] { "Id", "Age", "BloodType", "City", "ContactNumber", "Email", "FullName", "IsAvailable", "LastDonationDate", "RegistrationDate" },
                values: new object[,]
                {
                    { 1, 28, "A+", "Pune", "9876543210", "rahul@example.com", "Rahul Sharma", true, null, new DateTime(2026, 4, 10, 12, 21, 31, 165, DateTimeKind.Local).AddTicks(2280) },
                    { 2, 24, "O-", "Mumbai", "9876543211", "priya@example.com", "Priya Patel", true, null, new DateTime(2026, 4, 25, 12, 21, 31, 165, DateTimeKind.Local).AddTicks(2290) }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BloodInventories");

            migrationBuilder.DropTable(
                name: "BloodRequests");

            migrationBuilder.DropTable(
                name: "Donors");
        }
    }
}
