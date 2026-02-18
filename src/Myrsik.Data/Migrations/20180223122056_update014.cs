using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Myrsik.Data.Migrations
{
    public partial class update014 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Orders_Users_EditedById",
                table: "Orders");

            migrationBuilder.DropForeignKey(
                name: "FK_PeriodPrice_Orders_OrderId",
                table: "PeriodPrice");

            migrationBuilder.DropForeignKey(
                name: "FK_PeriodPrice_Products_ProductId",
                table: "PeriodPrice");

            migrationBuilder.DropPrimaryKey(
                name: "PK_PeriodPrice",
                table: "PeriodPrice");

            migrationBuilder.RenameTable(
                name: "PeriodPrice",
                newName: "PeriodPrices");

            migrationBuilder.RenameIndex(
                name: "IX_PeriodPrice_ProductId",
                table: "PeriodPrices",
                newName: "IX_PeriodPrices_ProductId");

            migrationBuilder.RenameIndex(
                name: "IX_PeriodPrice_OrderId",
                table: "PeriodPrices",
                newName: "IX_PeriodPrices_OrderId");

            migrationBuilder.AddColumn<string>(
                name: "Intervals",
                table: "OrderHistory",
                nullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "EditedById",
                table: "Orders",
                nullable: false,
                oldClrType: typeof(Guid),
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_PeriodPrices",
                table: "PeriodPrices",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_Users_EditedById",
                table: "Orders",
                column: "EditedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PeriodPrices_Orders_OrderId",
                table: "PeriodPrices",
                column: "OrderId",
                principalTable: "Orders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PeriodPrices_Products_ProductId",
                table: "PeriodPrices",
                column: "ProductId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Orders_Users_EditedById",
                table: "Orders");

            migrationBuilder.DropForeignKey(
                name: "FK_PeriodPrices_Orders_OrderId",
                table: "PeriodPrices");

            migrationBuilder.DropForeignKey(
                name: "FK_PeriodPrices_Products_ProductId",
                table: "PeriodPrices");

            migrationBuilder.DropPrimaryKey(
                name: "PK_PeriodPrices",
                table: "PeriodPrices");

            migrationBuilder.DropColumn(
                name: "Intervals",
                table: "OrderHistory");

            migrationBuilder.RenameTable(
                name: "PeriodPrices",
                newName: "PeriodPrice");

            migrationBuilder.RenameIndex(
                name: "IX_PeriodPrices_ProductId",
                table: "PeriodPrice",
                newName: "IX_PeriodPrice_ProductId");

            migrationBuilder.RenameIndex(
                name: "IX_PeriodPrices_OrderId",
                table: "PeriodPrice",
                newName: "IX_PeriodPrice_OrderId");

            migrationBuilder.AlterColumn<Guid>(
                name: "EditedById",
                table: "Orders",
                nullable: true,
                oldClrType: typeof(Guid));

            migrationBuilder.AddPrimaryKey(
                name: "PK_PeriodPrice",
                table: "PeriodPrice",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_Users_EditedById",
                table: "Orders",
                column: "EditedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PeriodPrice_Orders_OrderId",
                table: "PeriodPrice",
                column: "OrderId",
                principalTable: "Orders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PeriodPrice_Products_ProductId",
                table: "PeriodPrice",
                column: "ProductId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
