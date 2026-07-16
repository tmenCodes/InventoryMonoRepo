using System;
using IMS.Application.Projections;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IMS.Infrastructure.Migrations.IMSDbProjections
{
    /// <inheritdoc />
    public partial class InitialAfterReset : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("Npgsql:Enum:e_notification_types", "item_expired,item_quantity_warning,item_quantity_critical");

            migrationBuilder.CreateTable(
                name: "ItemNotificationProjections",
                columns: table => new
                {
                    ItemId = table.Column<Guid>(type: "uuid", nullable: false),
                    DepartmentId = table.Column<Guid>(type: "uuid", nullable: false),
                    DisplayName = table.Column<string>(type: "varchar", nullable: false),
                    LotNumber = table.Column<string>(type: "varchar", nullable: false),
                    IsCurrent = table.Column<bool>(type: "boolean", nullable: false),
                    IsNew = table.Column<bool>(type: "boolean", nullable: false),
                    IsDeactive = table.Column<bool>(type: "boolean", nullable: false),
                    Warning = table.Column<int>(type: "int", nullable: false),
                    Critical = table.Column<int>(type: "int", nullable: false),
                    Expiration = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    NotificationType = table.Column<ENotificationTypes>(type: "e_notification_types", nullable: false),
                    NotificationPreviewMessage = table.Column<string>(type: "varchar", nullable: false),
                    NotificationFullMessage = table.Column<string>(type: "varchar", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemNotificationProjections", x => x.ItemId);
                });

            migrationBuilder.CreateTable(
                name: "ItemQuantityProjections",
                columns: table => new
                {
                    ItemId = table.Column<Guid>(type: "uuid", nullable: false),
                    DisplayName = table.Column<string>(type: "varchar", nullable: false),
                    Description = table.Column<string>(type: "varchar", nullable: true),
                    LotNumber = table.Column<string>(type: "varchar", nullable: false),
                    IsCurrent = table.Column<bool>(type: "boolean", nullable: false),
                    IsNew = table.Column<bool>(type: "boolean", nullable: false),
                    WarningThreshold = table.Column<int>(type: "int", nullable: false),
                    CriticalThreshold = table.Column<int>(type: "int", nullable: false),
                    CountPerShippingBox = table.Column<int>(type: "int", nullable: false),
                    Expiration = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DepartmentName = table.Column<string>(type: "varchar", nullable: false),
                    DepartmentId = table.Column<Guid>(type: "uuid", nullable: false),
                    CurrentQuantity = table.Column<int>(type: "int", nullable: false),
                    LastUsed = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    LastReceived = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemQuantityProjections", x => x.ItemId);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ItemNotificationProjections");

            migrationBuilder.DropTable(
                name: "ItemQuantityProjections");

            migrationBuilder.Sql("DROP TYPE e_notification_types");
        }
    }
}
