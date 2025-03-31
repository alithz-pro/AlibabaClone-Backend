using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AlibabaClone.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class LocationFixdANdCollationAddedAndCouponAccountFixed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AccountRole_Account_AccountId",
                table: "AccountRole");

            migrationBuilder.DropForeignKey(
                name: "FK_AccountRole_Account_AccountId1",
                table: "AccountRole");

            migrationBuilder.DropForeignKey(
                name: "FK_AccountRole_Role_RoleId",
                table: "AccountRole");

            migrationBuilder.DropForeignKey(
                name: "FK_AccountRole_Role_RoleId1",
                table: "AccountRole");

            migrationBuilder.DropForeignKey(
                name: "FK_Coupon_Account_AccountId1",
                table: "Coupon");

            migrationBuilder.DropIndex(
                name: "IX_Coupon_AccountId1",
                table: "Coupon");

            migrationBuilder.DropIndex(
                name: "IX_AccountRole_AccountId1",
                table: "AccountRole");

            migrationBuilder.DropIndex(
                name: "IX_AccountRole_RoleId1",
                table: "AccountRole");

            migrationBuilder.DropColumn(
                name: "AccountId1",
                table: "Coupon");

            migrationBuilder.DropColumn(
                name: "AccountId1",
                table: "AccountRole");

            migrationBuilder.DropColumn(
                name: "RoleId1",
                table: "AccountRole");

            migrationBuilder.AlterDatabase(
                collation: "Persian_100_CI_AI");

            migrationBuilder.AddForeignKey(
                name: "FK_AccountRole_Account_AccountId",
                table: "AccountRole",
                column: "AccountId",
                principalTable: "Account",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AccountRole_Role_RoleId",
                table: "AccountRole",
                column: "RoleId",
                principalTable: "Role",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AccountRole_Account_AccountId",
                table: "AccountRole");

            migrationBuilder.DropForeignKey(
                name: "FK_AccountRole_Role_RoleId",
                table: "AccountRole");

            migrationBuilder.AlterDatabase(
                oldCollation: "Persian_100_CI_AI");

            migrationBuilder.AddColumn<Guid>(
                name: "AccountId1",
                table: "Coupon",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "AccountId1",
                table: "AccountRole",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<short>(
                name: "RoleId1",
                table: "AccountRole",
                type: "smallint",
                nullable: false,
                defaultValue: (short)0);

            migrationBuilder.CreateIndex(
                name: "IX_Coupon_AccountId1",
                table: "Coupon",
                column: "AccountId1");

            migrationBuilder.CreateIndex(
                name: "IX_AccountRole_AccountId1",
                table: "AccountRole",
                column: "AccountId1");

            migrationBuilder.CreateIndex(
                name: "IX_AccountRole_RoleId1",
                table: "AccountRole",
                column: "RoleId1");

            migrationBuilder.AddForeignKey(
                name: "FK_AccountRole_Account_AccountId",
                table: "AccountRole",
                column: "AccountId",
                principalTable: "Account",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AccountRole_Account_AccountId1",
                table: "AccountRole",
                column: "AccountId1",
                principalTable: "Account",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AccountRole_Role_RoleId",
                table: "AccountRole",
                column: "RoleId",
                principalTable: "Role",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AccountRole_Role_RoleId1",
                table: "AccountRole",
                column: "RoleId1",
                principalTable: "Role",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Coupon_Account_AccountId1",
                table: "Coupon",
                column: "AccountId1",
                principalTable: "Account",
                principalColumn: "Id");
        }
    }
}
