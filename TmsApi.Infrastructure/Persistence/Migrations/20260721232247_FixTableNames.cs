using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace TmsApi.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class FixTableNames : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Assessments_tms_Course_CourseId",
                table: "Assessments");

            migrationBuilder.DropForeignKey(
                name: "FK_Certificates_tms_Course_CourseId",
                table: "Certificates");

            migrationBuilder.DropForeignKey(
                name: "FK_Certificates_tms_student_StudentId",
                table: "Certificates");

            migrationBuilder.DropTable(
                name: "tms_Enrollment");

            migrationBuilder.DropTable(
                name: "tms_Course");

            migrationBuilder.DropTable(
                name: "tms_student");

            migrationBuilder.CreateTable(
                name: "tms_courses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Code = table.Column<string>(type: "text", nullable: false),
                    Title = table.Column<string>(type: "text", nullable: false),
                    MaxCapacity = table.Column<int>(type: "integer", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tms_courses", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tms_students",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    RegistrationNumber = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    GPA = table.Column<decimal>(type: "numeric", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tms_students", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tms_enrollments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    StudentId = table.Column<int>(type: "integer", nullable: false),
                    CourseId = table.Column<int>(type: "integer", nullable: false),
                    Grade = table.Column<decimal>(type: "numeric", nullable: true),
                    EnrolledAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsArchived = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tms_enrollments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tms_enrollments_tms_courses_CourseId",
                        column: x => x.CourseId,
                        principalTable: "tms_courses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tms_enrollments_tms_students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "tms_students",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_tms_enrollments_CourseId",
                table: "tms_enrollments",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_tms_enrollments_StudentId",
                table: "tms_enrollments",
                column: "StudentId");

            migrationBuilder.AddForeignKey(
                name: "FK_Assessments_tms_courses_CourseId",
                table: "Assessments",
                column: "CourseId",
                principalTable: "tms_courses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Certificates_tms_courses_CourseId",
                table: "Certificates",
                column: "CourseId",
                principalTable: "tms_courses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Certificates_tms_students_StudentId",
                table: "Certificates",
                column: "StudentId",
                principalTable: "tms_students",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Assessments_tms_courses_CourseId",
                table: "Assessments");

            migrationBuilder.DropForeignKey(
                name: "FK_Certificates_tms_courses_CourseId",
                table: "Certificates");

            migrationBuilder.DropForeignKey(
                name: "FK_Certificates_tms_students_StudentId",
                table: "Certificates");

            migrationBuilder.DropTable(
                name: "tms_enrollments");

            migrationBuilder.DropTable(
                name: "tms_courses");

            migrationBuilder.DropTable(
                name: "tms_students");

            migrationBuilder.CreateTable(
                name: "tms_Course",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    MaxCapacity = table.Column<int>(type: "integer", nullable: false),
                    Title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tms_Course", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tms_student",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    GPA = table.Column<decimal>(type: "numeric", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    LastUpdated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    RegistrationNumber = table.Column<string>(type: "text", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tms_student", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tms_Enrollment",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CourseId = table.Column<int>(type: "integer", nullable: false),
                    StudentId = table.Column<int>(type: "integer", nullable: false),
                    EnrolledAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Grade = table.Column<decimal>(type: "numeric", nullable: true),
                    IsArchived = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tms_Enrollment", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tms_Enrollment_tms_Course_CourseId",
                        column: x => x.CourseId,
                        principalTable: "tms_Course",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tms_Enrollment_tms_student_StudentId",
                        column: x => x.StudentId,
                        principalTable: "tms_student",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_tms_Course_Code",
                table: "tms_Course",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_tms_Enrollment_CourseId",
                table: "tms_Enrollment",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_tms_Enrollment_StudentId",
                table: "tms_Enrollment",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_tms_student_RegistrationNumber",
                table: "tms_student",
                column: "RegistrationNumber",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Assessments_tms_Course_CourseId",
                table: "Assessments",
                column: "CourseId",
                principalTable: "tms_Course",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Certificates_tms_Course_CourseId",
                table: "Certificates",
                column: "CourseId",
                principalTable: "tms_Course",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Certificates_tms_student_StudentId",
                table: "Certificates",
                column: "StudentId",
                principalTable: "tms_student",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
