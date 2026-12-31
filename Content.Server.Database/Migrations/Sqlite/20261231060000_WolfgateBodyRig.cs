using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Content.Server.Database.Migrations.Sqlite
{
    /// <inheritdoc />
    public partial class WolfgateBodyRig : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Tables and column of the custom bodies: the bodies themselves, each player's library, and who may not share.
            migrationBuilder.AddColumn<string>(
                name: "body_rig",
                table: "profile",
                type: "TEXT",
                maxLength: 64,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "wolfgate_body_rig",
                columns: table => new
                {
                    hash = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                    data = table.Column<byte[]>(type: "BLOB", nullable: false),
                    uploader_user_id = table.Column<Guid>(type: "TEXT", nullable: false),
                    uploaded_at = table.Column<DateTime>(type: "TEXT", nullable: false),
                    blocked = table.Column<bool>(type: "INTEGER", nullable: false),
                    unlisted = table.Column<bool>(type: "INTEGER", nullable: false),
                    unused_since = table.Column<DateTime>(type: "TEXT", nullable: true),
                    revision = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_wolfgate_body_rig", x => x.hash);
                });

            migrationBuilder.CreateTable(
                name: "wolfgate_body_rig_sharing_ban",
                columns: table => new
                {
                    player_user_id = table.Column<Guid>(type: "TEXT", nullable: false),
                    banned_by = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                    banned_at = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_wolfgate_body_rig_sharing_ban", x => x.player_user_id);
                });

            migrationBuilder.CreateTable(
                name: "wolfgate_body_rig_entry",
                columns: table => new
                {
                    wolfgate_body_rig_entry_id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    player_user_id = table.Column<Guid>(type: "TEXT", nullable: false),
                    name = table.Column<string>(type: "TEXT", maxLength: 32, nullable: false),
                    body_hash = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                    slot = table.Column<int>(type: "INTEGER", nullable: true),
                    updated_at = table.Column<DateTime>(type: "TEXT", nullable: false),
                    part = table.Column<bool>(type: "INTEGER", nullable: false),
                    published_at = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_wolfgate_body_rig_entry", x => x.wolfgate_body_rig_entry_id);
                    table.ForeignKey(
                        name: "FK_wolfgate_body_rig_entry_body",
                        column: x => x.body_hash,
                        principalTable: "wolfgate_body_rig",
                        principalColumn: "hash",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_profile_body_rig",
                table: "profile",
                column: "body_rig");

            migrationBuilder.CreateIndex(
                name: "IX_wolfgate_body_rig_uploader_user_id_uploaded_at",
                table: "wolfgate_body_rig",
                columns: new[] { "uploader_user_id", "uploaded_at" });

            migrationBuilder.CreateIndex(
                name: "IX_wolfgate_body_rig_entry_body_hash",
                table: "wolfgate_body_rig_entry",
                column: "body_hash");

            migrationBuilder.CreateIndex(
                name: "IX_wolfgate_body_rig_entry_part_published_at",
                table: "wolfgate_body_rig_entry",
                columns: new[] { "part", "published_at" });

            migrationBuilder.CreateIndex(
                name: "IX_wolfgate_body_rig_entry_player_user_id",
                table: "wolfgate_body_rig_entry",
                column: "player_user_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "wolfgate_body_rig_entry");

            migrationBuilder.DropTable(
                name: "wolfgate_body_rig_sharing_ban");

            migrationBuilder.DropTable(
                name: "wolfgate_body_rig");

            migrationBuilder.DropIndex(
                name: "IX_profile_body_rig",
                table: "profile");

            migrationBuilder.DropColumn(
                name: "body_rig",
                table: "profile");
        }
    }
}
