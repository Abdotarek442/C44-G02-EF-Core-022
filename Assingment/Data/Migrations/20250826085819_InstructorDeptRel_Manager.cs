using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Assingment.Data.Migrations
{
    /// <inheritdoc />
    public partial class InstructorDeptRel_Manager : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Ins_Id",
                table: "Departments",
                newName: "InstructorId");

            migrationBuilder.CreateIndex(
                name: "IX_Departments_InstructorId",
                table: "Departments",
                column: "InstructorId");

            migrationBuilder.AddForeignKey(
                name: "FK_Departments_InstructorTable_InstructorId",
                table: "Departments",
                column: "InstructorId",
                principalTable: "InstructorTable",
                principalColumn: "Ins_Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Departments_InstructorTable_InstructorId",
                table: "Departments");

            migrationBuilder.DropIndex(
                name: "IX_Departments_InstructorId",
                table: "Departments");

            migrationBuilder.RenameColumn(
                name: "InstructorId",
                table: "Departments",
                newName: "Ins_Id");
        }
    }
}
