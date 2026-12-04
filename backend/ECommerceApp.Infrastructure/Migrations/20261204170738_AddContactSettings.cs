using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ECommerceApp.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddContactSettings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ContactSettings",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    WhatsappDigits = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    WhatsappDisplay = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    PhoneE164 = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    PhoneDisplay = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(320)", maxLength: 320, nullable: false),
                    InstagramUrl = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: false),
                    FacebookUrl = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: false),
                    TiktokUrl = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: false),
                    XUrl = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContactSettings", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ContactSettings");
        }
    }
}
