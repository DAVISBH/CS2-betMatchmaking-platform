using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cs2MatchPlatform.Api.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "GameServers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Host = table.Column<string>(type: "TEXT", maxLength: 255, nullable: false),
                    GamePort = table.Column<int>(type: "INTEGER", nullable: false),
                    RconPort = table.Column<int>(type: "INTEGER", nullable: false),
                    RconPasswordEncrypted = table.Column<string>(type: "TEXT", maxLength: 1024, nullable: false),
                    Region = table.Column<string>(type: "TEXT", maxLength: 32, nullable: false),
                    Status = table.Column<string>(type: "TEXT", maxLength: 32, nullable: false),
                    CurrentMatchId = table.Column<Guid>(type: "TEXT", nullable: true),
                    LastHealthCheckAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    IsEnabled = table.Column<bool>(type: "INTEGER", nullable: false),
                    ConcurrencyVersion = table.Column<int>(type: "INTEGER", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GameServers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    SteamId64 = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    Nickname = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    AvatarUrl = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    Role = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    PenaltyUntil = table.Column<DateTime>(type: "TEXT", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    LastLoginAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Matches",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    JoinCode = table.Column<string>(type: "TEXT", maxLength: 12, nullable: false),
                    HostUserId = table.Column<Guid>(type: "TEXT", nullable: false),
                    ServerId = table.Column<Guid>(type: "TEXT", nullable: true),
                    MapName = table.Column<string>(type: "TEXT", maxLength: 64, nullable: true),
                    Status = table.Column<string>(type: "TEXT", maxLength: 32, nullable: false),
                    TeamAName = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false, defaultValue: "Time A"),
                    TeamBName = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false, defaultValue: "Time B"),
                    ScoreTeamA = table.Column<int>(type: "INTEGER", nullable: false, defaultValue: 0),
                    ScoreTeamB = table.Column<int>(type: "INTEGER", nullable: false, defaultValue: 0),
                    ConfigTokenHash = table.Column<string>(type: "TEXT", maxLength: 64, nullable: true),
                    FailureReason = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    ReadyCheckExpiresAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    ConnectExpiresAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    StartedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    FinishedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    ConcurrencyVersion = table.Column<int>(type: "INTEGER", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Matches", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Matches_GameServers_ServerId",
                        column: x => x.ServerId,
                        principalTable: "GameServers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Matches_Users_HostUserId",
                        column: x => x.HostUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MatchEvents",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    MatchId = table.Column<Guid>(type: "TEXT", nullable: false),
                    ExternalEventId = table.Column<string>(type: "TEXT", maxLength: 128, nullable: true),
                    EventType = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                    PayloadJson = table.Column<string>(type: "TEXT", nullable: false),
                    ReceivedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MatchEvents", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MatchEvents_Matches_MatchId",
                        column: x => x.MatchId,
                        principalTable: "Matches",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MatchParticipants",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    MatchId = table.Column<Guid>(type: "TEXT", nullable: false),
                    UserId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Team = table.Column<string>(type: "TEXT", maxLength: 8, nullable: false),
                    IsCaptain = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: false),
                    ReadyStatus = table.Column<string>(type: "TEXT", maxLength: 16, nullable: false),
                    ConnectedToServer = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: false),
                    JoinedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MatchParticipants", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MatchParticipants_Matches_MatchId",
                        column: x => x.MatchId,
                        principalTable: "Matches",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MatchParticipants_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RconCommandLogs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    ServerId = table.Column<Guid>(type: "TEXT", nullable: false),
                    MatchId = table.Column<Guid>(type: "TEXT", nullable: true),
                    CommandMasked = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    Success = table.Column<bool>(type: "INTEGER", nullable: false),
                    ResponseSummary = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: true),
                    DurationMs = table.Column<int>(type: "INTEGER", nullable: false),
                    ExecutedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RconCommandLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RconCommandLogs_GameServers_ServerId",
                        column: x => x.ServerId,
                        principalTable: "GameServers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RconCommandLogs_Matches_MatchId",
                        column: x => x.MatchId,
                        principalTable: "Matches",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateIndex(
                name: "IX_GameServers_CurrentMatchId",
                table: "GameServers",
                column: "CurrentMatchId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_GameServers_Host_GamePort",
                table: "GameServers",
                columns: new[] { "Host", "GamePort" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_GameServers_Name",
                table: "GameServers",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_GameServers_Status_IsEnabled_LastHealthCheckAt",
                table: "GameServers",
                columns: new[] { "Status", "IsEnabled", "LastHealthCheckAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Matches_ConfigTokenHash",
                table: "Matches",
                column: "ConfigTokenHash",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Matches_HostUserId",
                table: "Matches",
                column: "HostUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Matches_JoinCode",
                table: "Matches",
                column: "JoinCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Matches_ServerId",
                table: "Matches",
                column: "ServerId");

            migrationBuilder.CreateIndex(
                name: "IX_Matches_Status_ConnectExpiresAt",
                table: "Matches",
                columns: new[] { "Status", "ConnectExpiresAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Matches_Status_ReadyCheckExpiresAt",
                table: "Matches",
                columns: new[] { "Status", "ReadyCheckExpiresAt" });

            migrationBuilder.CreateIndex(
                name: "IX_MatchEvents_MatchId_ExternalEventId",
                table: "MatchEvents",
                columns: new[] { "MatchId", "ExternalEventId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MatchEvents_MatchId_ReceivedAt",
                table: "MatchEvents",
                columns: new[] { "MatchId", "ReceivedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_MatchParticipants_MatchId_UserId",
                table: "MatchParticipants",
                columns: new[] { "MatchId", "UserId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MatchParticipants_UserId",
                table: "MatchParticipants",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_RconCommandLogs_MatchId",
                table: "RconCommandLogs",
                column: "MatchId");

            migrationBuilder.CreateIndex(
                name: "IX_RconCommandLogs_ServerId_ExecutedAt",
                table: "RconCommandLogs",
                columns: new[] { "ServerId", "ExecutedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Users_SteamId64",
                table: "Users",
                column: "SteamId64",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MatchEvents");

            migrationBuilder.DropTable(
                name: "MatchParticipants");

            migrationBuilder.DropTable(
                name: "RconCommandLogs");

            migrationBuilder.DropTable(
                name: "Matches");

            migrationBuilder.DropTable(
                name: "GameServers");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
