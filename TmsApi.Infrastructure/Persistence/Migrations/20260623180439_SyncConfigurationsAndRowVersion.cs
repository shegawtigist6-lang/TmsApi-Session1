using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TmsApi.Infrastructure.Persistence.Migrations;

    /// <inheritdoc />
    public partial class SyncConfigurationsAndRowVersion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Certificates_Students_StudentId",
                table: "Certificates");

            migrationBuilder.DropForeignKey(
                name: "FK_tms_Enrollment_Students_StudentId",
                table: "tms_Enrollment");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Students",
                table: "Students");

            migrationBuilder.RenameTable(
                name: "Students",
                newName: "tms_student");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "tms_student",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                table: "tms_student",
                type: "bytea",
                rowVersion: true,
                nullable: false,
                defaultValue: new byte[0]);

            migrationBuilder.AddPrimaryKey(
                name: "PK_tms_student",
                table: "tms_student",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_tms_student_RegistrationNumber",
                table: "tms_student",
                column: "RegistrationNumber",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Certificates_tms_student_StudentId",
                table: "Certificates",
                column: "StudentId",
                principalTable: "tms_student",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_tms_Enrollment_tms_student_StudentId",
                table: "tms_Enrollment",
                column: "StudentId",
                principalTable: "tms_student",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Certificates_tms_student_StudentId",
                table: "Certificates");

            migrationBuilder.DropForeignKey(
                name: "FK_tms_Enrollment_tms_student_StudentId",
                table: "tms_Enrollment");

            migrationBuilder.DropPrimaryKey(
                name: "PK_tms_student",
                table: "tms_student");

            migrationBuilder.DropIndex(
                name: "IX_tms_student_RegistrationNumber",
                table: "tms_student");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                table: "tms_student");

            migrationBuilder.RenameTable(
                name: "tms_student",
                newName: "Students");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Students",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Students",
                table: "Students",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Certificates_Students_StudentId",
                table: "Certificates",
                column: "StudentId",
                principalTable: "Students",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_tms_Enrollment_Students_StudentId",
                table: "tms_Enrollment",
                column: "StudentId",
                principalTable: "Students",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
