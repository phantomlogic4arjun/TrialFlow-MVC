using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TrialFlow.Enrollment.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialEnrollment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "NextSubjectNumber",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    SubjectNumber = table.Column<int>(type: "int", nullable: false),
                    Version = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NextSubjectNumber", x => x.Id);
                    table.CheckConstraint("CK_NextSubjectNumber_SingleRow", "[Id] = 1");
                });

            migrationBuilder.CreateTable(
                name: "Subjects",
                columns: table => new
                {
                    SubjectId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SubjectNumber = table.Column<string>(type: "nvarchar(4)", maxLength: 4, nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedDateUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Subjects", x => x.SubjectId);
                });

            migrationBuilder.InsertData(
                table: "NextSubjectNumber",
                columns: new[] { "Id", "SubjectNumber" },
                values: new object[] { 1, 1 });

            migrationBuilder.CreateIndex(
                name: "IX_Subjects_SubjectNumber",
                table: "Subjects",
                column: "SubjectNumber",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "NextSubjectNumber");

            migrationBuilder.DropTable(
                name: "Subjects");
        }
    }
}
