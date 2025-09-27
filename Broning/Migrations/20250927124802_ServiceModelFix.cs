using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Broning.Migrations
{
    /// <inheritdoc />
    public partial class ServiceModelFix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Bookings_Providers_ProviderId",
                table: "Bookings");

            migrationBuilder.DropIndex(
                name: "IX_Bookings_ProviderId_StartTime",
                table: "Bookings");

            migrationBuilder.DropIndex(
                name: "IX_Bookings_ServiceId",
                table: "Bookings");

            migrationBuilder.DropColumn(
                name: "ProviderId",
                table: "Bookings");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_ServiceId_StartTime",
                table: "Bookings",
                columns: new[] { "ServiceId", "StartTime" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Bookings_ServiceId_StartTime",
                table: "Bookings");

            migrationBuilder.AddColumn<Guid>(
                name: "ProviderId",
                table: "Bookings",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_ProviderId_StartTime",
                table: "Bookings",
                columns: new[] { "ProviderId", "StartTime" });

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_ServiceId",
                table: "Bookings",
                column: "ServiceId");

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_Providers_ProviderId",
                table: "Bookings",
                column: "ProviderId",
                principalTable: "Providers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
