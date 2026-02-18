using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Myrsik.Data.Migrations
{
    public partial class update016 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Products_EditedById",
                table: "Products",
                column: "EditedById");

            migrationBuilder.AddForeignKey(
                name: "FK_Products_Users_EditedById",
                table: "Products",
                column: "EditedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Products_Users_EditedById",
                table: "Products");

            migrationBuilder.DropIndex(
                name: "IX_Products_EditedById",
                table: "Products");
        }
    }
}
