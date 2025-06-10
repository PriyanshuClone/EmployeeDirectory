using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmployeeDirectory.Migrations
{
    public partial class addedforeignkeyintoemployeedetails : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "CompanyBranchId",
                table: "Employeedetails",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "DepartmentId",
                table: "Employeedetails",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "DesignationId",
                table: "Employeedetails",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "EmployeeId",
                table: "Contactdetails",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_Employeedetails_CompanyBranchId",
                table: "Employeedetails",
                column: "CompanyBranchId");

            migrationBuilder.CreateIndex(
                name: "IX_Employeedetails_DepartmentId",
                table: "Employeedetails",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_Employeedetails_DesignationId",
                table: "Employeedetails",
                column: "DesignationId");

            migrationBuilder.CreateIndex(
                name: "IX_Contactdetails_EmployeeId",
                table: "Contactdetails",
                column: "EmployeeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Contactdetails_Employeedetails_EmployeeId",
                table: "Contactdetails",
                column: "EmployeeId",
                principalTable: "Employeedetails",
                principalColumn: "EmployeeId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Employeedetails_companyBranches_CompanyBranchId",
                table: "Employeedetails",
                column: "CompanyBranchId",
                principalTable: "companyBranches",
                principalColumn: "CompanyBranchId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Employeedetails_Employeedepartments_DepartmentId",
                table: "Employeedetails",
                column: "DepartmentId",
                principalTable: "Employeedepartments",
                principalColumn: "DepartmentId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Employeedetails_EmployeeDesignations_DesignationId",
                table: "Employeedetails",
                column: "DesignationId",
                principalTable: "EmployeeDesignations",
                principalColumn: "DesignationId",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Contactdetails_Employeedetails_EmployeeId",
                table: "Contactdetails");

            migrationBuilder.DropForeignKey(
                name: "FK_Employeedetails_companyBranches_CompanyBranchId",
                table: "Employeedetails");

            migrationBuilder.DropForeignKey(
                name: "FK_Employeedetails_Employeedepartments_DepartmentId",
                table: "Employeedetails");

            migrationBuilder.DropForeignKey(
                name: "FK_Employeedetails_EmployeeDesignations_DesignationId",
                table: "Employeedetails");

            migrationBuilder.DropIndex(
                name: "IX_Employeedetails_CompanyBranchId",
                table: "Employeedetails");

            migrationBuilder.DropIndex(
                name: "IX_Employeedetails_DepartmentId",
                table: "Employeedetails");

            migrationBuilder.DropIndex(
                name: "IX_Employeedetails_DesignationId",
                table: "Employeedetails");

            migrationBuilder.DropIndex(
                name: "IX_Contactdetails_EmployeeId",
                table: "Contactdetails");

            migrationBuilder.DropColumn(
                name: "CompanyBranchId",
                table: "Employeedetails");

            migrationBuilder.DropColumn(
                name: "DepartmentId",
                table: "Employeedetails");

            migrationBuilder.DropColumn(
                name: "DesignationId",
                table: "Employeedetails");

            migrationBuilder.DropColumn(
                name: "EmployeeId",
                table: "Contactdetails");
        }
    }
}
