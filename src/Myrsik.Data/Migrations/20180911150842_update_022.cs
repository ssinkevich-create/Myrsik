using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Myrsik.Data.Migrations
{
    public partial class update_022 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OrderId",
                table: "PeriodPrices");

            migrationBuilder.RenameColumn(
                name: "EndTime",
                table: "OrderDetails",
                newName: "EndDate");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "EndDate",
                table: "OrderDetails",
                newName: "EndTime");

            migrationBuilder.AddColumn<Guid>(
                name: "OrderId",
                table: "PeriodPrices",
                nullable: true);
        }
    }
}
