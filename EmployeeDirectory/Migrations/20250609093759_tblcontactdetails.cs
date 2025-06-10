using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmployeeDirectory.Migrations
{
    public partial class tblcontactdetails : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Contactdetails",
                columns: table => new
                {
                    EmployeeContactDetailsId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PersonalEmailId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WorkPhoneNo = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Contactdetails", x => x.EmployeeContactDetailsId);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Contactdetails");
        }
    }
}
