using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Myrsik.Data.Migrations
{
    public partial class update7 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Bundle",
                table: "Products",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VideoUri",
                table: "Products",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "PeriodType",
                table: "PeriodPrice",
                nullable: false,
                oldClrType: typeof(string),
                oldNullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Bundle",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "VideoUri",
                table: "Products");

            migrationBuilder.AlterColumn<string>(
                name: "PeriodType",
                table: "PeriodPrice",
                nullable: true,
                oldClrType: typeof(int));
        }
    }
}
