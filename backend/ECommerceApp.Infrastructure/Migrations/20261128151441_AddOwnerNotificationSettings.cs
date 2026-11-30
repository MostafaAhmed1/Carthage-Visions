using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ECommerceApp.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddOwnerNotificationSettings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "LowStockNotificationsEnabled",
                table: "StorePaymentSettings",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<string>(
                name: "NotificationEmail",
                table: "StorePaymentSettings",
                type: "nvarchar(320)",
                maxLength: 320,
                nullable: false,
                defaultValue: "carthage.consult9@gmail.com");

            migrationBuilder.AddColumn<bool>(
                name: "OrderNotificationsEnabled",
                table: "StorePaymentSettings",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<bool>(
                name: "PaymentNotificationsEnabled",
                table: "StorePaymentSettings",
                type: "bit",
                nullable: false,
                defaultValue: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LowStockNotificationsEnabled",
                table: "StorePaymentSettings");

            migrationBuilder.DropColumn(
                name: "NotificationEmail",
                table: "StorePaymentSettings");

            migrationBuilder.DropColumn(
                name: "OrderNotificationsEnabled",
                table: "StorePaymentSettings");

            migrationBuilder.DropColumn(
                name: "PaymentNotificationsEnabled",
                table: "StorePaymentSettings");
        }
    }
}
