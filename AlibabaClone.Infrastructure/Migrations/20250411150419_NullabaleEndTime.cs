using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AlibabaClone.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class NullabaleEndTime : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Account_Person_PersonId",
                table: "Account");

            migrationBuilder.DropForeignKey(
                name: "FK_AccountRole_Account_AccountId",
                table: "AccountRole");

            migrationBuilder.DropForeignKey(
                name: "FK_AccountRole_Role_RoleId",
                table: "AccountRole");

            migrationBuilder.DropForeignKey(
                name: "FK_Coupon_Account_AccountId",
                table: "Coupon");

            migrationBuilder.DropForeignKey(
                name: "FK_Location_City_CityId",
                table: "Location");

            migrationBuilder.DropForeignKey(
                name: "FK_Location_LocationType_LocationTypeId",
                table: "Location");

            migrationBuilder.DropForeignKey(
                name: "FK_Person_Gender_GenderId",
                table: "Person");

            migrationBuilder.DropForeignKey(
                name: "FK_Seat_Vehicle_VehicleId",
                table: "Seat");

            migrationBuilder.DropForeignKey(
                name: "FK_Ticket_Account_BuyerId",
                table: "Ticket");

            migrationBuilder.DropForeignKey(
                name: "FK_Ticket_Person_CompanionId",
                table: "Ticket");

            migrationBuilder.DropForeignKey(
                name: "FK_Ticket_Person_TravelerId",
                table: "Ticket");

            migrationBuilder.DropForeignKey(
                name: "FK_Ticket_Seat_SeatId",
                table: "Ticket");

            migrationBuilder.DropForeignKey(
                name: "FK_Ticket_TicketStatus_TicketStatusId",
                table: "Ticket");

            migrationBuilder.DropForeignKey(
                name: "FK_Ticket_Transportation_TransportationId",
                table: "Ticket");

            migrationBuilder.DropForeignKey(
                name: "FK_Transaction_Coupon_CouponId",
                table: "Transaction");

            migrationBuilder.DropForeignKey(
                name: "FK_Transaction_Ticket_TicketId",
                table: "Transaction");

            migrationBuilder.DropForeignKey(
                name: "FK_Transportation_Company_CompanyId",
                table: "Transportation");

            migrationBuilder.DropForeignKey(
                name: "FK_Transportation_Location_FromLocationId",
                table: "Transportation");

            migrationBuilder.DropForeignKey(
                name: "FK_Transportation_Location_ToLocationId",
                table: "Transportation");

            migrationBuilder.DropForeignKey(
                name: "FK_Transportation_Vehicle_VehicleId",
                table: "Transportation");

            migrationBuilder.DropForeignKey(
                name: "FK_Vehicle_VehicleType_VehicleTypeId",
                table: "Vehicle");

            migrationBuilder.DropPrimaryKey(
                name: "PK_VehicleType",
                table: "VehicleType");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Vehicle",
                table: "Vehicle");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Transportation",
                table: "Transportation");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Transaction",
                table: "Transaction");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TicketStatus",
                table: "TicketStatus");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Ticket",
                table: "Ticket");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Seat",
                table: "Seat");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Role",
                table: "Role");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Person",
                table: "Person");

            migrationBuilder.DropPrimaryKey(
                name: "PK_LocationType",
                table: "LocationType");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Location",
                table: "Location");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Gender",
                table: "Gender");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Coupon",
                table: "Coupon");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Company",
                table: "Company");

            migrationBuilder.DropPrimaryKey(
                name: "PK_City",
                table: "City");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AccountRole",
                table: "AccountRole");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Account",
                table: "Account");

            migrationBuilder.RenameTable(
                name: "VehicleType",
                newName: "VehicleTypes");

            migrationBuilder.RenameTable(
                name: "Vehicle",
                newName: "Vehicles");

            migrationBuilder.RenameTable(
                name: "Transportation",
                newName: "Transportations");

            migrationBuilder.RenameTable(
                name: "Transaction",
                newName: "Transactions");

            migrationBuilder.RenameTable(
                name: "TicketStatus",
                newName: "TicketStatuses");

            migrationBuilder.RenameTable(
                name: "Ticket",
                newName: "Tickets");

            migrationBuilder.RenameTable(
                name: "Seat",
                newName: "Seats");

            migrationBuilder.RenameTable(
                name: "Role",
                newName: "Roles");

            migrationBuilder.RenameTable(
                name: "Person",
                newName: "People");

            migrationBuilder.RenameTable(
                name: "LocationType",
                newName: "LocationTypes");

            migrationBuilder.RenameTable(
                name: "Location",
                newName: "Locations");

            migrationBuilder.RenameTable(
                name: "Gender",
                newName: "Genders");

            migrationBuilder.RenameTable(
                name: "Coupon",
                newName: "Coupons");

            migrationBuilder.RenameTable(
                name: "Company",
                newName: "Companies");

            migrationBuilder.RenameTable(
                name: "City",
                newName: "Cities");

            migrationBuilder.RenameTable(
                name: "AccountRole",
                newName: "AccountRoles");

            migrationBuilder.RenameTable(
                name: "Account",
                newName: "Accounts");

            migrationBuilder.RenameIndex(
                name: "IX_VehicleType_Id",
                table: "VehicleTypes",
                newName: "IX_VehicleTypes_Id");

            migrationBuilder.RenameIndex(
                name: "IX_Vehicle_VehicleTypeId",
                table: "Vehicles",
                newName: "IX_Vehicles_VehicleTypeId");

            migrationBuilder.RenameIndex(
                name: "IX_Vehicle_PlateNumber",
                table: "Vehicles",
                newName: "IX_Vehicles_PlateNumber");

            migrationBuilder.RenameIndex(
                name: "IX_Transportation_VehicleId",
                table: "Transportations",
                newName: "IX_Transportations_VehicleId");

            migrationBuilder.RenameIndex(
                name: "IX_Transportation_ToLocationId",
                table: "Transportations",
                newName: "IX_Transportations_ToLocationId");

            migrationBuilder.RenameIndex(
                name: "IX_Transportation_FromLocationId",
                table: "Transportations",
                newName: "IX_Transportations_FromLocationId");

            migrationBuilder.RenameIndex(
                name: "IX_Transportation_CompanyId",
                table: "Transportations",
                newName: "IX_Transportations_CompanyId");

            migrationBuilder.RenameIndex(
                name: "IX_Transaction_TicketId",
                table: "Transactions",
                newName: "IX_Transactions_TicketId");

            migrationBuilder.RenameIndex(
                name: "IX_Transaction_CouponId",
                table: "Transactions",
                newName: "IX_Transactions_CouponId");

            migrationBuilder.RenameIndex(
                name: "IX_TicketStatus_Title",
                table: "TicketStatuses",
                newName: "IX_TicketStatuses_Title");

            migrationBuilder.RenameIndex(
                name: "IX_Ticket_TravelerId",
                table: "Tickets",
                newName: "IX_Tickets_TravelerId");

            migrationBuilder.RenameIndex(
                name: "IX_Ticket_TransportationId",
                table: "Tickets",
                newName: "IX_Tickets_TransportationId");

            migrationBuilder.RenameIndex(
                name: "IX_Ticket_TicketStatusId",
                table: "Tickets",
                newName: "IX_Tickets_TicketStatusId");

            migrationBuilder.RenameIndex(
                name: "IX_Ticket_SeatId",
                table: "Tickets",
                newName: "IX_Tickets_SeatId");

            migrationBuilder.RenameIndex(
                name: "IX_Ticket_CompanionId",
                table: "Tickets",
                newName: "IX_Tickets_CompanionId");

            migrationBuilder.RenameIndex(
                name: "IX_Ticket_BuyerId",
                table: "Tickets",
                newName: "IX_Tickets_BuyerId");

            migrationBuilder.RenameIndex(
                name: "IX_Seat_VehicleId",
                table: "Seats",
                newName: "IX_Seats_VehicleId");

            migrationBuilder.RenameIndex(
                name: "IX_Role_Title",
                table: "Roles",
                newName: "IX_Roles_Title");

            migrationBuilder.RenameIndex(
                name: "IX_Person_IdNumber",
                table: "People",
                newName: "IX_People_IdNumber");

            migrationBuilder.RenameIndex(
                name: "IX_Person_GenderId",
                table: "People",
                newName: "IX_People_GenderId");

            migrationBuilder.RenameIndex(
                name: "IX_LocationType_Title",
                table: "LocationTypes",
                newName: "IX_LocationTypes_Title");

            migrationBuilder.RenameIndex(
                name: "IX_Location_LocationTypeId",
                table: "Locations",
                newName: "IX_Locations_LocationTypeId");

            migrationBuilder.RenameIndex(
                name: "IX_Location_CityId",
                table: "Locations",
                newName: "IX_Locations_CityId");

            migrationBuilder.RenameIndex(
                name: "IX_Gender_Title",
                table: "Genders",
                newName: "IX_Genders_Title");

            migrationBuilder.RenameIndex(
                name: "IX_Coupon_AccountId",
                table: "Coupons",
                newName: "IX_Coupons_AccountId");

            migrationBuilder.RenameIndex(
                name: "IX_Company_Title",
                table: "Companies",
                newName: "IX_Companies_Title");

            migrationBuilder.RenameIndex(
                name: "IX_City_Title",
                table: "Cities",
                newName: "IX_Cities_Title");

            migrationBuilder.RenameIndex(
                name: "IX_AccountRole_RoleId",
                table: "AccountRoles",
                newName: "IX_AccountRoles_RoleId");

            migrationBuilder.RenameIndex(
                name: "IX_Account_PersonId",
                table: "Accounts",
                newName: "IX_Accounts_PersonId");

            migrationBuilder.AlterColumn<DateTime>(
                name: "EndDateTime",
                table: "Transportations",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AddPrimaryKey(
                name: "PK_VehicleTypes",
                table: "VehicleTypes",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Vehicles",
                table: "Vehicles",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Transportations",
                table: "Transportations",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Transactions",
                table: "Transactions",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TicketStatuses",
                table: "TicketStatuses",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Tickets",
                table: "Tickets",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Seats",
                table: "Seats",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Roles",
                table: "Roles",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_People",
                table: "People",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_LocationTypes",
                table: "LocationTypes",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Locations",
                table: "Locations",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Genders",
                table: "Genders",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Coupons",
                table: "Coupons",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Companies",
                table: "Companies",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Cities",
                table: "Cities",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AccountRoles",
                table: "AccountRoles",
                columns: new[] { "AccountId", "RoleId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_Accounts",
                table: "Accounts",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AccountRoles_Accounts_AccountId",
                table: "AccountRoles",
                column: "AccountId",
                principalTable: "Accounts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AccountRoles_Roles_RoleId",
                table: "AccountRoles",
                column: "RoleId",
                principalTable: "Roles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Accounts_People_PersonId",
                table: "Accounts",
                column: "PersonId",
                principalTable: "People",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Coupons_Accounts_AccountId",
                table: "Coupons",
                column: "AccountId",
                principalTable: "Accounts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Locations_Cities_CityId",
                table: "Locations",
                column: "CityId",
                principalTable: "Cities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Locations_LocationTypes_LocationTypeId",
                table: "Locations",
                column: "LocationTypeId",
                principalTable: "LocationTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_People_Genders_GenderId",
                table: "People",
                column: "GenderId",
                principalTable: "Genders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Seats_Vehicles_VehicleId",
                table: "Seats",
                column: "VehicleId",
                principalTable: "Vehicles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Tickets_Accounts_BuyerId",
                table: "Tickets",
                column: "BuyerId",
                principalTable: "Accounts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Tickets_People_CompanionId",
                table: "Tickets",
                column: "CompanionId",
                principalTable: "People",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Tickets_People_TravelerId",
                table: "Tickets",
                column: "TravelerId",
                principalTable: "People",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Tickets_Seats_SeatId",
                table: "Tickets",
                column: "SeatId",
                principalTable: "Seats",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Tickets_TicketStatuses_TicketStatusId",
                table: "Tickets",
                column: "TicketStatusId",
                principalTable: "TicketStatuses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Tickets_Transportations_TransportationId",
                table: "Tickets",
                column: "TransportationId",
                principalTable: "Transportations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Transactions_Coupons_CouponId",
                table: "Transactions",
                column: "CouponId",
                principalTable: "Coupons",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Transactions_Tickets_TicketId",
                table: "Transactions",
                column: "TicketId",
                principalTable: "Tickets",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Transportations_Companies_CompanyId",
                table: "Transportations",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Transportations_Locations_FromLocationId",
                table: "Transportations",
                column: "FromLocationId",
                principalTable: "Locations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Transportations_Locations_ToLocationId",
                table: "Transportations",
                column: "ToLocationId",
                principalTable: "Locations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Transportations_Vehicles_VehicleId",
                table: "Transportations",
                column: "VehicleId",
                principalTable: "Vehicles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Vehicles_VehicleTypes_VehicleTypeId",
                table: "Vehicles",
                column: "VehicleTypeId",
                principalTable: "VehicleTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AccountRoles_Accounts_AccountId",
                table: "AccountRoles");

            migrationBuilder.DropForeignKey(
                name: "FK_AccountRoles_Roles_RoleId",
                table: "AccountRoles");

            migrationBuilder.DropForeignKey(
                name: "FK_Accounts_People_PersonId",
                table: "Accounts");

            migrationBuilder.DropForeignKey(
                name: "FK_Coupons_Accounts_AccountId",
                table: "Coupons");

            migrationBuilder.DropForeignKey(
                name: "FK_Locations_Cities_CityId",
                table: "Locations");

            migrationBuilder.DropForeignKey(
                name: "FK_Locations_LocationTypes_LocationTypeId",
                table: "Locations");

            migrationBuilder.DropForeignKey(
                name: "FK_People_Genders_GenderId",
                table: "People");

            migrationBuilder.DropForeignKey(
                name: "FK_Seats_Vehicles_VehicleId",
                table: "Seats");

            migrationBuilder.DropForeignKey(
                name: "FK_Tickets_Accounts_BuyerId",
                table: "Tickets");

            migrationBuilder.DropForeignKey(
                name: "FK_Tickets_People_CompanionId",
                table: "Tickets");

            migrationBuilder.DropForeignKey(
                name: "FK_Tickets_People_TravelerId",
                table: "Tickets");

            migrationBuilder.DropForeignKey(
                name: "FK_Tickets_Seats_SeatId",
                table: "Tickets");

            migrationBuilder.DropForeignKey(
                name: "FK_Tickets_TicketStatuses_TicketStatusId",
                table: "Tickets");

            migrationBuilder.DropForeignKey(
                name: "FK_Tickets_Transportations_TransportationId",
                table: "Tickets");

            migrationBuilder.DropForeignKey(
                name: "FK_Transactions_Coupons_CouponId",
                table: "Transactions");

            migrationBuilder.DropForeignKey(
                name: "FK_Transactions_Tickets_TicketId",
                table: "Transactions");

            migrationBuilder.DropForeignKey(
                name: "FK_Transportations_Companies_CompanyId",
                table: "Transportations");

            migrationBuilder.DropForeignKey(
                name: "FK_Transportations_Locations_FromLocationId",
                table: "Transportations");

            migrationBuilder.DropForeignKey(
                name: "FK_Transportations_Locations_ToLocationId",
                table: "Transportations");

            migrationBuilder.DropForeignKey(
                name: "FK_Transportations_Vehicles_VehicleId",
                table: "Transportations");

            migrationBuilder.DropForeignKey(
                name: "FK_Vehicles_VehicleTypes_VehicleTypeId",
                table: "Vehicles");

            migrationBuilder.DropPrimaryKey(
                name: "PK_VehicleTypes",
                table: "VehicleTypes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Vehicles",
                table: "Vehicles");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Transportations",
                table: "Transportations");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Transactions",
                table: "Transactions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TicketStatuses",
                table: "TicketStatuses");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Tickets",
                table: "Tickets");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Seats",
                table: "Seats");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Roles",
                table: "Roles");

            migrationBuilder.DropPrimaryKey(
                name: "PK_People",
                table: "People");

            migrationBuilder.DropPrimaryKey(
                name: "PK_LocationTypes",
                table: "LocationTypes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Locations",
                table: "Locations");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Genders",
                table: "Genders");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Coupons",
                table: "Coupons");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Companies",
                table: "Companies");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Cities",
                table: "Cities");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Accounts",
                table: "Accounts");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AccountRoles",
                table: "AccountRoles");

            migrationBuilder.RenameTable(
                name: "VehicleTypes",
                newName: "VehicleType");

            migrationBuilder.RenameTable(
                name: "Vehicles",
                newName: "Vehicle");

            migrationBuilder.RenameTable(
                name: "Transportations",
                newName: "Transportation");

            migrationBuilder.RenameTable(
                name: "Transactions",
                newName: "Transaction");

            migrationBuilder.RenameTable(
                name: "TicketStatuses",
                newName: "TicketStatus");

            migrationBuilder.RenameTable(
                name: "Tickets",
                newName: "Ticket");

            migrationBuilder.RenameTable(
                name: "Seats",
                newName: "Seat");

            migrationBuilder.RenameTable(
                name: "Roles",
                newName: "Role");

            migrationBuilder.RenameTable(
                name: "People",
                newName: "Person");

            migrationBuilder.RenameTable(
                name: "LocationTypes",
                newName: "LocationType");

            migrationBuilder.RenameTable(
                name: "Locations",
                newName: "Location");

            migrationBuilder.RenameTable(
                name: "Genders",
                newName: "Gender");

            migrationBuilder.RenameTable(
                name: "Coupons",
                newName: "Coupon");

            migrationBuilder.RenameTable(
                name: "Companies",
                newName: "Company");

            migrationBuilder.RenameTable(
                name: "Cities",
                newName: "City");

            migrationBuilder.RenameTable(
                name: "Accounts",
                newName: "Account");

            migrationBuilder.RenameTable(
                name: "AccountRoles",
                newName: "AccountRole");

            migrationBuilder.RenameIndex(
                name: "IX_VehicleTypes_Id",
                table: "VehicleType",
                newName: "IX_VehicleType_Id");

            migrationBuilder.RenameIndex(
                name: "IX_Vehicles_VehicleTypeId",
                table: "Vehicle",
                newName: "IX_Vehicle_VehicleTypeId");

            migrationBuilder.RenameIndex(
                name: "IX_Vehicles_PlateNumber",
                table: "Vehicle",
                newName: "IX_Vehicle_PlateNumber");

            migrationBuilder.RenameIndex(
                name: "IX_Transportations_VehicleId",
                table: "Transportation",
                newName: "IX_Transportation_VehicleId");

            migrationBuilder.RenameIndex(
                name: "IX_Transportations_ToLocationId",
                table: "Transportation",
                newName: "IX_Transportation_ToLocationId");

            migrationBuilder.RenameIndex(
                name: "IX_Transportations_FromLocationId",
                table: "Transportation",
                newName: "IX_Transportation_FromLocationId");

            migrationBuilder.RenameIndex(
                name: "IX_Transportations_CompanyId",
                table: "Transportation",
                newName: "IX_Transportation_CompanyId");

            migrationBuilder.RenameIndex(
                name: "IX_Transactions_TicketId",
                table: "Transaction",
                newName: "IX_Transaction_TicketId");

            migrationBuilder.RenameIndex(
                name: "IX_Transactions_CouponId",
                table: "Transaction",
                newName: "IX_Transaction_CouponId");

            migrationBuilder.RenameIndex(
                name: "IX_TicketStatuses_Title",
                table: "TicketStatus",
                newName: "IX_TicketStatus_Title");

            migrationBuilder.RenameIndex(
                name: "IX_Tickets_TravelerId",
                table: "Ticket",
                newName: "IX_Ticket_TravelerId");

            migrationBuilder.RenameIndex(
                name: "IX_Tickets_TransportationId",
                table: "Ticket",
                newName: "IX_Ticket_TransportationId");

            migrationBuilder.RenameIndex(
                name: "IX_Tickets_TicketStatusId",
                table: "Ticket",
                newName: "IX_Ticket_TicketStatusId");

            migrationBuilder.RenameIndex(
                name: "IX_Tickets_SeatId",
                table: "Ticket",
                newName: "IX_Ticket_SeatId");

            migrationBuilder.RenameIndex(
                name: "IX_Tickets_CompanionId",
                table: "Ticket",
                newName: "IX_Ticket_CompanionId");

            migrationBuilder.RenameIndex(
                name: "IX_Tickets_BuyerId",
                table: "Ticket",
                newName: "IX_Ticket_BuyerId");

            migrationBuilder.RenameIndex(
                name: "IX_Seats_VehicleId",
                table: "Seat",
                newName: "IX_Seat_VehicleId");

            migrationBuilder.RenameIndex(
                name: "IX_Roles_Title",
                table: "Role",
                newName: "IX_Role_Title");

            migrationBuilder.RenameIndex(
                name: "IX_People_IdNumber",
                table: "Person",
                newName: "IX_Person_IdNumber");

            migrationBuilder.RenameIndex(
                name: "IX_People_GenderId",
                table: "Person",
                newName: "IX_Person_GenderId");

            migrationBuilder.RenameIndex(
                name: "IX_LocationTypes_Title",
                table: "LocationType",
                newName: "IX_LocationType_Title");

            migrationBuilder.RenameIndex(
                name: "IX_Locations_LocationTypeId",
                table: "Location",
                newName: "IX_Location_LocationTypeId");

            migrationBuilder.RenameIndex(
                name: "IX_Locations_CityId",
                table: "Location",
                newName: "IX_Location_CityId");

            migrationBuilder.RenameIndex(
                name: "IX_Genders_Title",
                table: "Gender",
                newName: "IX_Gender_Title");

            migrationBuilder.RenameIndex(
                name: "IX_Coupons_AccountId",
                table: "Coupon",
                newName: "IX_Coupon_AccountId");

            migrationBuilder.RenameIndex(
                name: "IX_Companies_Title",
                table: "Company",
                newName: "IX_Company_Title");

            migrationBuilder.RenameIndex(
                name: "IX_Cities_Title",
                table: "City",
                newName: "IX_City_Title");

            migrationBuilder.RenameIndex(
                name: "IX_Accounts_PersonId",
                table: "Account",
                newName: "IX_Account_PersonId");

            migrationBuilder.RenameIndex(
                name: "IX_AccountRoles_RoleId",
                table: "AccountRole",
                newName: "IX_AccountRole_RoleId");

            migrationBuilder.AlterColumn<DateTime>(
                name: "EndDateTime",
                table: "Transportation",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_VehicleType",
                table: "VehicleType",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Vehicle",
                table: "Vehicle",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Transportation",
                table: "Transportation",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Transaction",
                table: "Transaction",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TicketStatus",
                table: "TicketStatus",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Ticket",
                table: "Ticket",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Seat",
                table: "Seat",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Role",
                table: "Role",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Person",
                table: "Person",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_LocationType",
                table: "LocationType",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Location",
                table: "Location",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Gender",
                table: "Gender",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Coupon",
                table: "Coupon",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Company",
                table: "Company",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_City",
                table: "City",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Account",
                table: "Account",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AccountRole",
                table: "AccountRole",
                columns: new[] { "AccountId", "RoleId" });

            migrationBuilder.AddForeignKey(
                name: "FK_Account_Person_PersonId",
                table: "Account",
                column: "PersonId",
                principalTable: "Person",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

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

            migrationBuilder.AddForeignKey(
                name: "FK_Coupon_Account_AccountId",
                table: "Coupon",
                column: "AccountId",
                principalTable: "Account",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Location_City_CityId",
                table: "Location",
                column: "CityId",
                principalTable: "City",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Location_LocationType_LocationTypeId",
                table: "Location",
                column: "LocationTypeId",
                principalTable: "LocationType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Person_Gender_GenderId",
                table: "Person",
                column: "GenderId",
                principalTable: "Gender",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Seat_Vehicle_VehicleId",
                table: "Seat",
                column: "VehicleId",
                principalTable: "Vehicle",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Ticket_Account_BuyerId",
                table: "Ticket",
                column: "BuyerId",
                principalTable: "Account",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Ticket_Person_CompanionId",
                table: "Ticket",
                column: "CompanionId",
                principalTable: "Person",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Ticket_Person_TravelerId",
                table: "Ticket",
                column: "TravelerId",
                principalTable: "Person",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Ticket_Seat_SeatId",
                table: "Ticket",
                column: "SeatId",
                principalTable: "Seat",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Ticket_TicketStatus_TicketStatusId",
                table: "Ticket",
                column: "TicketStatusId",
                principalTable: "TicketStatus",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Ticket_Transportation_TransportationId",
                table: "Ticket",
                column: "TransportationId",
                principalTable: "Transportation",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Transaction_Coupon_CouponId",
                table: "Transaction",
                column: "CouponId",
                principalTable: "Coupon",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Transaction_Ticket_TicketId",
                table: "Transaction",
                column: "TicketId",
                principalTable: "Ticket",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Transportation_Company_CompanyId",
                table: "Transportation",
                column: "CompanyId",
                principalTable: "Company",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Transportation_Location_FromLocationId",
                table: "Transportation",
                column: "FromLocationId",
                principalTable: "Location",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Transportation_Location_ToLocationId",
                table: "Transportation",
                column: "ToLocationId",
                principalTable: "Location",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Transportation_Vehicle_VehicleId",
                table: "Transportation",
                column: "VehicleId",
                principalTable: "Vehicle",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Vehicle_VehicleType_VehicleTypeId",
                table: "Vehicle",
                column: "VehicleTypeId",
                principalTable: "VehicleType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
