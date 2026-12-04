using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ECommerceApp.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddAnalyticsSettings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AnalyticsSettings",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AnalyticsEnabled = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    Ga4MeasurementId = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    MetaPixelId = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    MetaCapiEnabled = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    MetaCapiTokenEncrypted = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: false),
                    MetaTestEventCode = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    GoogleAdsConversionId = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    GoogleAdsDeveloperTokenEncrypted = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AnalyticsSettings", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AnalyticsSettings");
        }
    }
}
