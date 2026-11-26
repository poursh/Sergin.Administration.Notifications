using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sergin.Administration.Notifications.Infrastructure.Data.Migrations;

/// <inheritdoc />
public partial class InitialCreate : Migration
{
    private static readonly string[] RecipientRaisedAtColumns = ["recipient_user_id", "raised_at_utc"];
    private static readonly bool[] RecipientRaisedAtDescending = [false, true];

    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(
            name: "nt");

        migrationBuilder.AlterDatabase()
            .Annotation("Npgsql:PostgresExtension:ltree", ",,");

        migrationBuilder.CreateTable(
            name: "inbox_messages",
            schema: "nt",
            columns: table => new
            {
                message_id = table.Column<Guid>(type: "uuid", nullable: false),
                handler = table.Column<string>(type: "text", nullable: false),
                processed_on_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_inbox_messages", x => new { x.message_id, x.handler });
            });

        migrationBuilder.CreateTable(
            name: "notification",
            schema: "nt",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                kind = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                recipient_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                audience_scope_id = table.Column<Guid>(type: "uuid", nullable: true),
                audience_scope_path = table.Column<string>(type: "ltree", nullable: true),
                required_permission = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                arguments = table.Column<string>(type: "jsonb", nullable: false),
                title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                body = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                subject_schema = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                subject_root = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                subject_id = table.Column<Guid>(type: "uuid", nullable: true),
                href = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                importance = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                raised_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                expires_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                source_event_id = table.Column<Guid>(type: "uuid", nullable: true),
                created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                created_by = table.Column<Guid>(type: "uuid", nullable: false),
                deleted_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                deleted_by = table.Column<Guid>(type: "uuid", nullable: true),
                modified_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                modified_by = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_notification", x => x.id);
                table.CheckConstraint("ck_notification_one_recipient", "(recipient_user_id IS NULL) <> (audience_scope_id IS NULL)");
                table.CheckConstraint("ck_notification_soft_delete", "(deleted_at_utc IS NULL) = (deleted_by IS NULL)");
            });

        migrationBuilder.CreateTable(
            name: "outbox_messages",
            schema: "nt",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                type = table.Column<string>(type: "text", nullable: false),
                content = table.Column<string>(type: "jsonb", nullable: false),
                occurred_on_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                correlation_id = table.Column<string>(type: "text", nullable: false),
                causation_id = table.Column<Guid>(type: "uuid", nullable: true),
                attempts = table.Column<int>(type: "integer", nullable: false),
                next_attempt_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                processed_on_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                error = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_outbox_messages", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "notification_receipt",
            schema: "nt",
            columns: table => new
            {
                notification_id = table.Column<Guid>(type: "uuid", nullable: false),
                user_id = table.Column<Guid>(type: "uuid", nullable: false),
                read_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                acknowledged_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                created_by = table.Column<Guid>(type: "uuid", nullable: false),
                deleted_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                deleted_by = table.Column<Guid>(type: "uuid", nullable: true),
                modified_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                modified_by = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_notification_receipt", x => new { x.notification_id, x.user_id });
                table.CheckConstraint("ck_notification_receipt_soft_delete", "(deleted_at_utc IS NULL) = (deleted_by IS NULL)");
                table.ForeignKey(
                    name: "fk_notification_receipt_notification_notification_id",
                    column: x => x.notification_id,
                    principalSchema: "nt",
                    principalTable: "notification",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "ix_notification_audience_scope_path",
            schema: "nt",
            table: "notification",
            column: "audience_scope_path")
            .Annotation("Npgsql:IndexMethod", "gist");

        migrationBuilder.CreateIndex(
            name: "ix_notification_audience_scope_id",
            schema: "nt",
            table: "notification",
            column: "audience_scope_id",
            filter: "audience_scope_id IS NOT NULL AND deleted_at_utc IS NULL");

        migrationBuilder.CreateIndex(
            name: "ix_notification_recipient_user_id_raised_at_utc",
            schema: "nt",
            table: "notification",
            columns: RecipientRaisedAtColumns,
            descending: RecipientRaisedAtDescending,
            filter: "recipient_user_id IS NOT NULL AND deleted_at_utc IS NULL");

        migrationBuilder.CreateIndex(
            name: "ix_notification_required_permission",
            schema: "nt",
            table: "notification",
            column: "required_permission",
            filter: "required_permission IS NOT NULL AND deleted_at_utc IS NULL");

        migrationBuilder.CreateIndex(
            name: "ix_notification_source_event_id",
            schema: "nt",
            table: "notification",
            column: "source_event_id",
            unique: true,
            filter: "source_event_id IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "ix_outbox_messages_unprocessed",
            schema: "nt",
            table: "outbox_messages",
            column: "id",
            filter: "processed_on_utc IS NULL");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "inbox_messages",
            schema: "nt");

        migrationBuilder.DropTable(
            name: "notification_receipt",
            schema: "nt");

        migrationBuilder.DropTable(
            name: "outbox_messages",
            schema: "nt");

        migrationBuilder.DropTable(
            name: "notification",
            schema: "nt");
    }
}
