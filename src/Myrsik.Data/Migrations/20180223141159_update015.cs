using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Myrsik.Data.Migrations
{
    public partial class update015 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProductHistory_Users_EditedById",
                table: "ProductHistory");

            migrationBuilder.DropForeignKey(
                name: "FK_ProductHistory_Customers_IssuedToId",
                table: "ProductHistory");

            migrationBuilder.DropForeignKey(
                name: "FK_ProductHistory_Products_ProductId",
                table: "ProductHistory");

            migrationBuilder.DropIndex(
                name: "IX_ProductHistory_EditedById",
                table: "ProductHistory");

            migrationBuilder.DropIndex(
                name: "IX_ProductHistory_IssuedToId",
                table: "ProductHistory");

            migrationBuilder.DropIndex(
                name: "IX_ProductHistory_ProductId",
                table: "ProductHistory");

            migrationBuilder.DropColumn(
                name: "Comment",
                table: "ProductHistory");

            migrationBuilder.DropColumn(
                name: "IssuedToId",
                table: "ProductHistory");

            migrationBuilder.DropColumn(
                name: "ProductStatus",
                table: "ProductHistory");

            migrationBuilder.AlterColumn<Guid>(
                name: "EditedById",
                table: "ProductHistory",
                nullable: false,
                oldClrType: typeof(Guid),
                oldNullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CategoryId",
                table: "ProductHistory",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "ProductHistory",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Manufacturer",
                table: "ProductHistory",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "ProductHistory",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "ProductHistory",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<Guid>(
                name: "EditedById",
                table: "Products",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CategoryId",
                table: "ProductHistory");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "ProductHistory");

            migrationBuilder.DropColumn(
                name: "Manufacturer",
                table: "ProductHistory");

            migrationBuilder.DropColumn(
                name: "Name",
                table: "ProductHistory");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "ProductHistory");

            migrationBuilder.DropColumn(
                name: "EditedById",
                table: "Products");

            migrationBuilder.AlterColumn<Guid>(
                name: "EditedById",
                table: "ProductHistory",
                nullable: true,
                oldClrType: typeof(Guid));

            migrationBuilder.AddColumn<string>(
                name: "Comment",
                table: "ProductHistory",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "IssuedToId",
                table: "ProductHistory",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ProductStatus",
                table: "ProductHistory",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_ProductHistory_EditedById",
                table: "ProductHistory",
                column: "EditedById");

            migrationBuilder.CreateIndex(
                name: "IX_ProductHistory_IssuedToId",
                table: "ProductHistory",
                column: "IssuedToId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductHistory_ProductId",
                table: "ProductHistory",
                column: "ProductId");

            migrationBuilder.AddForeignKey(
                name: "FK_ProductHistory_Users_EditedById",
                table: "ProductHistory",
                column: "EditedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ProductHistory_Customers_IssuedToId",
                table: "ProductHistory",
                column: "IssuedToId",
                principalTable: "Customers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ProductHistory_Products_ProductId",
                table: "ProductHistory",
                column: "ProductId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
