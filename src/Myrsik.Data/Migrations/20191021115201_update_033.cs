using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Myrsik.Data.Migrations
{
    public partial class update_033 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Color",
                table: "Orders",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SharePath",
                table: "Files",
                maxLength: 256,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrderRequests_ProductId",
                table: "OrderRequests",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderComments_UserId",
                table: "OrderComments",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_OrderComments_Users_UserId",
                table: "OrderComments",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_OrderRequests_Products_ProductId",
                table: "OrderRequests",
                column: "ProductId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OrderComments_Users_UserId",
                table: "OrderComments");

            migrationBuilder.DropForeignKey(
                name: "FK_OrderRequests_Products_ProductId",
                table: "OrderRequests");

            migrationBuilder.DropIndex(
                name: "IX_OrderRequests_ProductId",
                table: "OrderRequests");

            migrationBuilder.DropIndex(
                name: "IX_OrderComments_UserId",
                table: "OrderComments");

            migrationBuilder.DropColumn(
                name: "SharePath",
                table: "Files");

            migrationBuilder.AlterColumn<string>(
                name: "Color",
                table: "Orders",
                nullable: true,
                oldClrType: typeof(string),
                oldMaxLength: 20,
                oldNullable: true);
        }
    }
}
