using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TmsApi.Infrastructure.Persistence.Migrations;

    /// <inheritdoc />
    public partial class RenameCapacityToMaxCapacit : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_tms_Course_Code",
                table: "tms_Course");

            migrationBuilder.RenameColumn(
                name: "Capacity",
                table: "tms_Course",
                newName: "MaxCapacity");

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                table: "tms_Course",
                type: "character varying(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(150)",
                oldMaxLength: 150);

            migrationBuilder.CreateIndex(
                name: "IX_tms_Course_Code",
                table: "tms_Course",
                column: "Code",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_tms_Course_Code",
                table: "tms_Course");

            migrationBuilder.RenameColumn(
                name: "MaxCapacity",
                table: "tms_Course",
                newName: "Capacity");

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                table: "tms_Course",
                type: "character varying(150)",
                maxLength: 150,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(200)",
                oldMaxLength: 200);

            migrationBuilder.CreateIndex(
                name: "IX_tms_Course_Code",
                table: "tms_Course",
                column: "Code");
        }
    }
