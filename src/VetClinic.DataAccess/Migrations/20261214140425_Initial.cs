using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VetClinic.DataAccess.Migrations;

/// <inheritdoc />
public partial class _20261214140425_Initial : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(
            name: "VetClinic");

        migrationBuilder.CreateTable(
            name: "Employees",
            schema: "VetClinic",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                FirstName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                LastName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                Role = table.Column<int>(type: "int", nullable: false),
                Specialization = table.Column<int>(type: "int", nullable: true),
                HourlyRate = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                Status = table.Column<int>(type: "int", nullable: false),
                IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                LastModifiedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Employees", x => x.Id);
            });

        migrationBuilder.InsertData(
            schema: "VetClinic",
            table: "Employees",
            columns: new[] { "Id", "CreatedAt", "FirstName", "HourlyRate", "IsDeleted", "LastModifiedAt", "LastName", "Role", "Specialization", "Status" },
            values: new object[] { new Guid("162c2be4-42d6-8c0f-badf-019dc8c7bc0e"), new DateTimeOffset(new DateTime(2026, 1, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Sample", 25.00m, false, null, "Veterinarian", 1, 1, 2 });

        migrationBuilder.CreateIndex(
            name: "IX_Employees_LastName_FirstName",
            schema: "VetClinic",
            table: "Employees",
            columns: new[] { "LastName", "FirstName" },
            filter: "[IsDeleted] = 0");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Employees",
            schema: "VetClinic");
    }
}
