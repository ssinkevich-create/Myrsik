using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Myrsik.Data.Migrations
{
    public partial class update_019 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Products_SeoUrl",
                table: "Products");

            migrationBuilder.CreateIndex(
                name: "IX_Products_Name",
                table: "Products",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_Products_SeoUrl",
                table: "Products",
                column: "SeoUrl",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Categories_SeoUrl",
                table: "Categories",
                column: "SeoUrl",
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Products_Name",
                table: "Products");

            migrationBuilder.DropIndex(
                name: "IX_Products_SeoUrl",
                table: "Products");

            migrationBuilder.DropIndex(
                name: "IX_Categories_SeoUrl",
                table: "Categories");

            migrationBuilder.CreateIndex(
                name: "IX_Products_SeoUrl",
                table: "Products",
                column: "SeoUrl");
        }
    }
}
