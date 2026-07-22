using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TmsApi.Infrastructure.Persistence.Migrations;

    /// <inheritdoc />
    public partial class RefineTmsModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tms_assessments_tms_courses_CourseId",
                table: "tms_assessments");

            migrationBuilder.DropForeignKey(
                name: "FK_tms_certificates_tms_courses_CourseId",
                table: "tms_certificates");

            migrationBuilder.DropForeignKey(
                name: "FK_tms_certificates_tms_students_StudentId",
                table: "tms_certificates");

            migrationBuilder.DropForeignKey(
                name: "FK_tms_enrollments_tms_courses_CourseId",
                table: "tms_enrollments");

            migrationBuilder.DropForeignKey(
                name: "FK_tms_enrollments_tms_students_StudentId",
                table: "tms_enrollments");

            migrationBuilder.DropPrimaryKey(
                name: "PK_tms_students",
                table: "tms_students");

            migrationBuilder.DropIndex(
                name: "IX_tms_students_RegistrationNumber",
                table: "tms_students");

            migrationBuilder.DropPrimaryKey(
                name: "PK_tms_enrollments",
                table: "tms_enrollments");

            migrationBuilder.DropPrimaryKey(
                name: "PK_tms_courses",
                table: "tms_courses");

            migrationBuilder.DropPrimaryKey(
                name: "PK_tms_certificates",
                table: "tms_certificates");

            migrationBuilder.DropPrimaryKey(
                name: "PK_tms_assessments",
                table: "tms_assessments");

            migrationBuilder.RenameTable(
                name: "tms_students",
                newName: "Students");

            migrationBuilder.RenameTable(
                name: "tms_enrollments",
                newName: "tms_Enrollment");

            migrationBuilder.RenameTable(
                name: "tms_courses",
                newName: "tms_Course");

            migrationBuilder.RenameTable(
                name: "tms_certificates",
                newName: "Certificates");

            migrationBuilder.RenameTable(
                name: "tms_assessments",
                newName: "Assessments");

            migrationBuilder.RenameIndex(
                name: "IX_tms_enrollments_StudentId",
                table: "tms_Enrollment",
                newName: "IX_tms_Enrollment_StudentId");

            migrationBuilder.RenameIndex(
                name: "IX_tms_enrollments_CourseId",
                table: "tms_Enrollment",
                newName: "IX_tms_Enrollment_CourseId");

            migrationBuilder.RenameIndex(
                name: "IX_tms_certificates_StudentId",
                table: "Certificates",
                newName: "IX_Certificates_StudentId");

            migrationBuilder.RenameIndex(
                name: "IX_tms_certificates_CourseId",
                table: "Certificates",
                newName: "IX_Certificates_CourseId");

            migrationBuilder.RenameIndex(
                name: "IX_tms_assessments_CourseId",
                table: "Assessments",
                newName: "IX_Assessments_CourseId");

            migrationBuilder.AlterColumn<string>(
                name: "RegistrationNumber",
                table: "Students",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Students",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "SerialNumber",
                table: "Certificates",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                table: "Assessments",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Students",
                table: "Students",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_tms_Enrollment",
                table: "tms_Enrollment",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_tms_Course",
                table: "tms_Course",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Certificates",
                table: "Certificates",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Assessments",
                table: "Assessments",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_tms_Course_Code",
                table: "tms_Course",
                column: "Code");

            migrationBuilder.AddForeignKey(
                name: "FK_Assessments_tms_Course_CourseId",
                table: "Assessments",
                column: "CourseId",
                principalTable: "tms_Course",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Certificates_Students_StudentId",
                table: "Certificates",
                column: "StudentId",
                principalTable: "Students",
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
                name: "FK_tms_Enrollment_Students_StudentId",
                table: "tms_Enrollment",
                column: "StudentId",
                principalTable: "Students",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_tms_Enrollment_tms_Course_CourseId",
                table: "tms_Enrollment",
                column: "CourseId",
                principalTable: "tms_Course",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Assessments_tms_Course_CourseId",
                table: "Assessments");

            migrationBuilder.DropForeignKey(
                name: "FK_Certificates_Students_StudentId",
                table: "Certificates");

            migrationBuilder.DropForeignKey(
                name: "FK_Certificates_tms_Course_CourseId",
                table: "Certificates");

            migrationBuilder.DropForeignKey(
                name: "FK_tms_Enrollment_Students_StudentId",
                table: "tms_Enrollment");

            migrationBuilder.DropForeignKey(
                name: "FK_tms_Enrollment_tms_Course_CourseId",
                table: "tms_Enrollment");

            migrationBuilder.DropPrimaryKey(
                name: "PK_tms_Enrollment",
                table: "tms_Enrollment");

            migrationBuilder.DropPrimaryKey(
                name: "PK_tms_Course",
                table: "tms_Course");

            migrationBuilder.DropIndex(
                name: "IX_tms_Course_Code",
                table: "tms_Course");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Students",
                table: "Students");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Certificates",
                table: "Certificates");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Assessments",
                table: "Assessments");

            migrationBuilder.RenameTable(
                name: "tms_Enrollment",
                newName: "tms_enrollments");

            migrationBuilder.RenameTable(
                name: "tms_Course",
                newName: "tms_courses");

            migrationBuilder.RenameTable(
                name: "Students",
                newName: "tms_students");

            migrationBuilder.RenameTable(
                name: "Certificates",
                newName: "tms_certificates");

            migrationBuilder.RenameTable(
                name: "Assessments",
                newName: "tms_assessments");

            migrationBuilder.RenameIndex(
                name: "IX_tms_Enrollment_StudentId",
                table: "tms_enrollments",
                newName: "IX_tms_enrollments_StudentId");

            migrationBuilder.RenameIndex(
                name: "IX_tms_Enrollment_CourseId",
                table: "tms_enrollments",
                newName: "IX_tms_enrollments_CourseId");

            migrationBuilder.RenameIndex(
                name: "IX_Certificates_StudentId",
                table: "tms_certificates",
                newName: "IX_tms_certificates_StudentId");

            migrationBuilder.RenameIndex(
                name: "IX_Certificates_CourseId",
                table: "tms_certificates",
                newName: "IX_tms_certificates_CourseId");

            migrationBuilder.RenameIndex(
                name: "IX_Assessments_CourseId",
                table: "tms_assessments",
                newName: "IX_tms_assessments_CourseId");

            migrationBuilder.AlterColumn<string>(
                name: "RegistrationNumber",
                table: "tms_students",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "tms_students",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "SerialNumber",
                table: "tms_certificates",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                table: "tms_assessments",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AddPrimaryKey(
                name: "PK_tms_enrollments",
                table: "tms_enrollments",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_tms_courses",
                table: "tms_courses",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_tms_students",
                table: "tms_students",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_tms_certificates",
                table: "tms_certificates",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_tms_assessments",
                table: "tms_assessments",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_tms_students_RegistrationNumber",
                table: "tms_students",
                column: "RegistrationNumber",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_tms_assessments_tms_courses_CourseId",
                table: "tms_assessments",
                column: "CourseId",
                principalTable: "tms_courses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_tms_certificates_tms_courses_CourseId",
                table: "tms_certificates",
                column: "CourseId",
                principalTable: "tms_courses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_tms_certificates_tms_students_StudentId",
                table: "tms_certificates",
                column: "StudentId",
                principalTable: "tms_students",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_tms_enrollments_tms_courses_CourseId",
                table: "tms_enrollments",
                column: "CourseId",
                principalTable: "tms_courses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_tms_enrollments_tms_students_StudentId",
                table: "tms_enrollments",
                column: "StudentId",
                principalTable: "tms_students",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }

