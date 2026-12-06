using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AILogAnalyzerResearch.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddParticipantAccounts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "participant_code",
                table: "participants",
                type: "character varying(32)",
                maxLength: 32,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(16)",
                oldMaxLength: 16);

            migrationBuilder.AlterColumn<string>(
                name: "course",
                table: "participants",
                type: "character varying(6)",
                maxLength: 6,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(8)",
                oldMaxLength: 8);

            migrationBuilder.AddColumn<string>(
                name: "email",
                table: "participants",
                type: "character varying(254)",
                maxLength: 254,
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "last_login_at",
                table: "participants",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "normalized_email",
                table: "participants",
                type: "character varying(254)",
                maxLength: 254,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "password_hash",
                table: "participants",
                type: "character varying(512)",
                maxLength: 512,
                nullable: true);

            migrationBuilder.Sql(
                """
                UPDATE participants
                SET email = 'legacy-' || replace(id::text, '-', '') || '@invalid.local',
                    normalized_email = upper('legacy-' || replace(id::text, '-', '') || '@invalid.local'),
                    password_hash = 'LEGACY_ACCOUNT_REQUIRES_REGISTRATION';
                """);

            migrationBuilder.AlterColumn<string>(
                name: "email",
                table: "participants",
                type: "character varying(254)",
                maxLength: 254,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(254)",
                oldMaxLength: 254,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "normalized_email",
                table: "participants",
                type: "character varying(254)",
                maxLength: 254,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(254)",
                oldMaxLength: 254,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "password_hash",
                table: "participants",
                type: "character varying(512)",
                maxLength: 512,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(512)",
                oldMaxLength: 512,
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "ix_participants_normalized_email",
                table: "participants",
                column: "normalized_email",
                unique: true);

            migrationBuilder.AddCheckConstraint(
                name: "ck_participant_course_not_blank",
                table: "participants",
                sql: "course <> ''");

            migrationBuilder.AddCheckConstraint(
                name: "ck_participant_email_not_blank",
                table: "participants",
                sql: "normalized_email <> ''");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_participants_normalized_email",
                table: "participants");

            migrationBuilder.DropCheckConstraint(
                name: "ck_participant_course_not_blank",
                table: "participants");

            migrationBuilder.DropCheckConstraint(
                name: "ck_participant_email_not_blank",
                table: "participants");

            migrationBuilder.DropColumn(
                name: "email",
                table: "participants");

            migrationBuilder.DropColumn(
                name: "last_login_at",
                table: "participants");

            migrationBuilder.DropColumn(
                name: "normalized_email",
                table: "participants");

            migrationBuilder.DropColumn(
                name: "password_hash",
                table: "participants");

            migrationBuilder.AlterColumn<string>(
                name: "participant_code",
                table: "participants",
                type: "character varying(16)",
                maxLength: 16,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(32)",
                oldMaxLength: 32);

            migrationBuilder.AlterColumn<string>(
                name: "course",
                table: "participants",
                type: "character varying(8)",
                maxLength: 8,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(6)",
                oldMaxLength: 6);
        }
    }
}
