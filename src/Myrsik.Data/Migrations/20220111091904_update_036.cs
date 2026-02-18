using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Myrsik.Data.Migrations
{
    public partial class update_036 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Bundle",
                table: "ProductHistory",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "ProductHistory",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "GuaranteePrice",
                table: "ProductHistory",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<string>(
                name: "Info",
                table: "ProductHistory",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VideoUri",
                table: "ProductHistory",
                maxLength: 250,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Bundle",
                table: "ProductHistory");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "ProductHistory");

            migrationBuilder.DropColumn(
                name: "GuaranteePrice",
                table: "ProductHistory");

            migrationBuilder.DropColumn(
                name: "Info",
                table: "ProductHistory");

            migrationBuilder.DropColumn(
                name: "VideoUri",
                table: "ProductHistory");
        }
    }
}
