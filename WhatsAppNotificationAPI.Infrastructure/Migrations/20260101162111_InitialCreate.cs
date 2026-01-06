using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WhatsAppNotificationAPI.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "es");

            migrationBuilder.CreateTable(
                name: "wa_logs",
                schema: "es",
                columns: table => new
                {
                    message_guid = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    app_id = table.Column<Guid>(type: "uuid", nullable: false),
                    app_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    entry_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    machine_user = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    machine_name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    machine_ip = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_wa_logs", x => x.message_guid);
                });

            migrationBuilder.CreateTable(
                name: "wa_users",
                schema: "es",
                columns: table => new
                {
                    app_id = table.Column<Guid>(type: "uuid", maxLength: 50, nullable: false),
                    app_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    application_type = table.Column<int>(type: "integer", nullable: false),
                    credentials = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    entry_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    machine_user = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    machine_name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    machine_ip = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_wa_users", x => x.app_id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "wa_logs",
                schema: "es");

            migrationBuilder.DropTable(
                name: "wa_users",
                schema: "es");
        }
    }
}
