using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ECommerceApp.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class addUserToDirectTransfer : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "UserId",
                table: "DirectTransfer",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_DirectTransfer_UserId",
                table: "DirectTransfer",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_DirectTransfer_Users_UserId",
                table: "DirectTransfer",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DirectTransfer_Users_UserId",
                table: "DirectTransfer");

            migrationBuilder.DropIndex(
                name: "IX_DirectTransfer_UserId",
                table: "DirectTransfer");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "DirectTransfer");
        }
    }
}
