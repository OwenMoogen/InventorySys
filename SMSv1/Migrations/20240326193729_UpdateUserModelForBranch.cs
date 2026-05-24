using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SMSv1.Migrations
{
    public partial class UpdateUserModelForBranch : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BranchUUID",
                table: "AspNetUsers",
                type: "longtext",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BranchUUID",
                table: "AspNetUsers");
        }
    }
}
