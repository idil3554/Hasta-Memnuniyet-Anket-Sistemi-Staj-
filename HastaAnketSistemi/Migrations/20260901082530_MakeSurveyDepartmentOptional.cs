using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HastaAnketSistemi.Migrations
{
    /// <inheritdoc />
    public partial class MakeSurveyDepartmentOptional : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Surveys_Departments_DepartmentId",
                table: "Surveys");

            migrationBuilder.AlterColumn<int>(
                name: "DepartmentId",
                table: "Surveys",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_Surveys_Departments_DepartmentId",
                table: "Surveys",
                column: "DepartmentId",
                principalTable: "Departments",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Surveys_Departments_DepartmentId",
                table: "Surveys");

            migrationBuilder.AlterColumn<int>(
                name: "DepartmentId",
                table: "Surveys",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Surveys_Departments_DepartmentId",
                table: "Surveys",
                column: "DepartmentId",
                principalTable: "Departments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
