using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SUTask.Migrations
{
    /// <inheritdoc />
    public partial class Students_Migration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "GPA",
                table: "Students",
                type: "decimal(3,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.InsertData(
                table: "Students",
                columns: new[] { "id", "BirthDate", "EnrollmentDate", "FirstName", "GPA", "Gender", "IsDeleted", "LastName", "Major", "StudentId" },
                values: new object[,]
                {
                    { 1, new DateOnly(2004, 6, 28), new DateOnly(2022, 9, 1), "Mohamed", 3.85m, "Male", false, "Ali", "Computer Science", 2021001 },
                    { 2, new DateOnly(2005, 3, 15), new DateOnly(2023, 2, 1), "Leen", 3.92m, "Female", false, "Hassan", "Software Engineering", 2021002 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "GPA",
                table: "Students",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(3,2)");
        }
    }
}
