using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SMSv1.Migrations
{
    public partial class UpdateUserOTPv2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "OTPRequestDateTime",
                table: "AspNetUsers",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OTPRequestDateTime",
                table: "AspNetUsers");
        }
    }
}
