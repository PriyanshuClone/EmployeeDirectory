using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmployeeDirectory.Migrations
{
    public partial class addedforeignkeyintoemployeepersonaldetails : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "EmployeeId",
                table: "EmployeePersonalDetails",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_EmployeePersonalDetails_EmployeeId",
                table: "EmployeePersonalDetails",
                column: "EmployeeId");

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeePersonalDetails_Employeedetails_EmployeeId",
                table: "EmployeePersonalDetails",
                column: "EmployeeId",
                principalTable: "Employeedetails",
                principalColumn: "EmployeeId",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EmployeePersonalDetails_Employeedetails_EmployeeId",
                table: "EmployeePersonalDetails");

            migrationBuilder.DropIndex(
                name: "IX_EmployeePersonalDetails_EmployeeId",
                table: "EmployeePersonalDetails");

            migrationBuilder.DropColumn(
                name: "EmployeeId",
                table: "EmployeePersonalDetails");
        }
    }
}
