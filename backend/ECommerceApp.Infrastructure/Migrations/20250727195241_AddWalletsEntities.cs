using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ECommerceApp.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddWalletsEntities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DirectTransfer_Orders_OrderId",
                table: "DirectTransfer");

            migrationBuilder.DropColumn(
                name: "WalletAddress",
                table: "DirectTransfer");

            migrationBuilder.DropColumn(
                name: "WalletName",
                table: "DirectTransfer");

            migrationBuilder.AlterColumn<string>(
                name: "ProofImagePath",
                table: "DirectTransfer",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "CustomerNotes",
                table: "DirectTransfer",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "AdminNotes",
                table: "DirectTransfer",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "WalletId",
                table: "DirectTransfer",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateTable(
                name: "DirectTransferWallet",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DirectTransferWallet", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DirectTransfer_WalletId",
                table: "DirectTransfer",
                column: "WalletId");

            migrationBuilder.AddForeignKey(
                name: "FK_DirectTransfer_DirectTransferWallet_WalletId",
                table: "DirectTransfer",
                column: "WalletId",
                principalTable: "DirectTransferWallet",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DirectTransfer_Orders_OrderId",
                table: "DirectTransfer",
                column: "OrderId",
                principalTable: "Orders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DirectTransfer_DirectTransferWallet_WalletId",
                table: "DirectTransfer");

            migrationBuilder.DropForeignKey(
                name: "FK_DirectTransfer_Orders_OrderId",
                table: "DirectTransfer");

            migrationBuilder.DropTable(
                name: "DirectTransferWallet");

            migrationBuilder.DropIndex(
                name: "IX_DirectTransfer_WalletId",
                table: "DirectTransfer");

            migrationBuilder.DropColumn(
                name: "WalletId",
                table: "DirectTransfer");

            migrationBuilder.AlterColumn<string>(
                name: "ProofImagePath",
                table: "DirectTransfer",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<string>(
                name: "CustomerNotes",
                table: "DirectTransfer",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(1000)",
                oldMaxLength: 1000);

            migrationBuilder.AlterColumn<string>(
                name: "AdminNotes",
                table: "DirectTransfer",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(1000)",
                oldMaxLength: 1000,
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "WalletAddress",
                table: "DirectTransfer",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "WalletName",
                table: "DirectTransfer",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddForeignKey(
                name: "FK_DirectTransfer_Orders_OrderId",
                table: "DirectTransfer",
                column: "OrderId",
                principalTable: "Orders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
