using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace StudentReview.Migrations
{
    /// <inheritdoc />
    public partial class IntialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Classes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Classes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Subjects",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    FullMarks = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    PassMarks = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Subjects", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Terms",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Terms", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Students",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    RollNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ClassId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Students", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Students_Classes_ClassId",
                        column: x => x.ClassId,
                        principalTable: "Classes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Results",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StudentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TermId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ExamType = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    TotalMarksObtained = table.Column<decimal>(type: "decimal(6,2)", precision: 6, scale: 2, nullable: false),
                    Percentage = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    IsPassed = table.Column<bool>(type: "bit", nullable: false),
                    Rank = table.Column<int>(type: "int", nullable: true),
                    OverallRemarks = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    PublishedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Results", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Results_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Results_Terms_TermId",
                        column: x => x.TermId,
                        principalTable: "Terms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ResultSubjectMarks",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ResultId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SubjectId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MarksObtained = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    IsPassed = table.Column<bool>(type: "bit", nullable: false),
                    SubjectRemarks = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ResultSubjectMarks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ResultSubjectMarks_Results_ResultId",
                        column: x => x.ResultId,
                        principalTable: "Results",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ResultSubjectMarks_Subjects_SubjectId",
                        column: x => x.SubjectId,
                        principalTable: "Subjects",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Classes",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { new Guid("c1c1c1c1-c1c1-c1c1-c1c1-c1c1c1c1c111"), "Grade 10" },
                    { new Guid("c1c1c1c1-c1c1-c1c1-c1c1-c1c1c1c1c222"), "Grade 11" }
                });

            migrationBuilder.InsertData(
                table: "Subjects",
                columns: new[] { "Id", "Code", "FullMarks", "Name", "PassMarks" },
                values: new object[,]
                {
                    { new Guid("aaaaaaa1-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), "MATH-101", 100m, "Mathematics", 40m },
                    { new Guid("bbbbbbb2-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "ENG-102", 100m, "English", 40m },
                    { new Guid("ccccccc3-cccc-cccc-cccc-cccccccccccc"), "SCI-103", 100m, "Science", 40m },
                    { new Guid("ddddddd4-dddd-dddd-dddd-dddddddddddd"), "NEP-104", 100m, "Nepali", 40m },
                    { new Guid("eeeeeee5-eeee-eeee-eeee-eeeeeeeeeeee"), "COMP-105", 100m, "Computer Science", 40m }
                });

            migrationBuilder.InsertData(
                table: "Terms",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { new Guid("d1d1d1d1-d1d1-d1d1-d1d1-d1d1d1d1d111"), "First Term" },
                    { new Guid("d1d1d1d1-d1d1-d1d1-d1d1-d1d1d1d1d222"), "Second Term" },
                    { new Guid("d1d1d1d1-d1d1-d1d1-d1d1-d1d1d1d1d333"), "Final Term" }
                });

            migrationBuilder.InsertData(
                table: "Students",
                columns: new[] { "Id", "ClassId", "Name", "RollNumber" },
                values: new object[,]
                {
                    { new Guid("11111111-1111-1111-1111-111111111111"), new Guid("c1c1c1c1-c1c1-c1c1-c1c1-c1c1c1c1c111"), "Aarav Sharma", "S001" },
                    { new Guid("22222222-2222-2222-2222-222222222222"), new Guid("c1c1c1c1-c1c1-c1c1-c1c1-c1c1c1c1c111"), "Bipana Thapa", "S002" },
                    { new Guid("33333333-3333-3333-3333-333333333333"), new Guid("c1c1c1c1-c1c1-c1c1-c1c1-c1c1c1c1c111"), "Chandra Bahadur", "S003" },
                    { new Guid("44444444-4444-4444-4444-444444444444"), new Guid("c1c1c1c1-c1c1-c1c1-c1c1-c1c1c1c1c111"), "Deepa Rai", "S004" },
                    { new Guid("55555555-5555-5555-5555-555555555555"), new Guid("c1c1c1c1-c1c1-c1c1-c1c1-c1c1c1c1c111"), "Elina Joshi", "S005" }
                });

            migrationBuilder.InsertData(
                table: "Results",
                columns: new[] { "Id", "ExamType", "IsPassed", "OverallRemarks", "Percentage", "PublishedAt", "Rank", "StudentId", "TermId", "TotalMarksObtained" },
                values: new object[] { new Guid("f9f8f7f6-f5f4-f3f2-f1f0-000000000000"), "Regular", true, "Excellent academic performance throughout the term.", 86.00m, new DateTimeOffset(new DateTime(2026, 5, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1, new Guid("11111111-1111-1111-1111-111111111111"), new Guid("d1d1d1d1-d1d1-d1d1-d1d1-d1d1d1d1d111"), 430m });

            migrationBuilder.InsertData(
                table: "ResultSubjectMarks",
                columns: new[] { "Id", "IsPassed", "MarksObtained", "ResultId", "SubjectId", "SubjectRemarks" },
                values: new object[,]
                {
                    { new Guid("2dc94d6f-35e6-4344-87d2-85e671245ff6"), true, 90m, new Guid("f9f8f7f6-f5f4-f3f2-f1f0-000000000000"), new Guid("aaaaaaa1-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), "Superb execution in advanced problem-solving." },
                    { new Guid("4c50768a-668a-4c83-a5af-16929f0f01bf"), true, 82m, new Guid("f9f8f7f6-f5f4-f3f2-f1f0-000000000000"), new Guid("bbbbbbb2-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "Strong writing skills and vocabulary." },
                    { new Guid("60bb8815-09cc-485e-a8f5-3c20bf3cf64b"), true, 88m, new Guid("f9f8f7f6-f5f4-f3f2-f1f0-000000000000"), new Guid("ccccccc3-cccc-cccc-cccc-cccccccccccc"), "Shows a deep understanding of scientific concepts." },
                    { new Guid("6b1fa22d-7891-4c3f-a7b4-c9e918a42ec3"), true, 80m, new Guid("f9f8f7f6-f5f4-f3f2-f1f0-000000000000"), new Guid("ddddddd4-dddd-dddd-dddd-dddddddddddd"), "Very good expression and grammar." },
                    { new Guid("7557bf8f-c378-4b90-a56d-dd4ce4fe6df1"), true, 90m, new Guid("f9f8f7f6-f5f4-f3f2-f1f0-000000000000"), new Guid("eeeeeee5-eeee-eeee-eeee-eeeeeeeeeeee"), "Highly logical programming approach." }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Results_StudentId",
                table: "Results",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_Results_TermId",
                table: "Results",
                column: "TermId");

            migrationBuilder.CreateIndex(
                name: "IX_ResultSubjectMarks_ResultId",
                table: "ResultSubjectMarks",
                column: "ResultId");

            migrationBuilder.CreateIndex(
                name: "IX_ResultSubjectMarks_SubjectId",
                table: "ResultSubjectMarks",
                column: "SubjectId");

            migrationBuilder.CreateIndex(
                name: "IX_Students_ClassId",
                table: "Students",
                column: "ClassId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ResultSubjectMarks");

            migrationBuilder.DropTable(
                name: "Results");

            migrationBuilder.DropTable(
                name: "Subjects");

            migrationBuilder.DropTable(
                name: "Students");

            migrationBuilder.DropTable(
                name: "Terms");

            migrationBuilder.DropTable(
                name: "Classes");
        }
    }
}
