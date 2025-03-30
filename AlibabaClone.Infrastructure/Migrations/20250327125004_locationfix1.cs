using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AlibabaClone.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class locationfix1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Transportation_Location_LocationId",
                table: "Transportation");

            migrationBuilder.DropIndex(
                name: "IX_Transportation_LocationId",
                table: "Transportation");

            migrationBuilder.DropColumn(
                name: "LocationId",
                table: "Transportation");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "LocationId",
                table: "Transportation",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Transportation_LocationId",
                table: "Transportation",
                column: "LocationId");

            migrationBuilder.AddForeignKey(
                name: "FK_Transportation_Location_LocationId",
                table: "Transportation",
                column: "LocationId",
                principalTable: "Location",
                principalColumn: "Id");
        }
    }
}
