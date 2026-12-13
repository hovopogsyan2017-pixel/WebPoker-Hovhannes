using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebPoker.Migrations.Poker;

/// <inheritdoc />
public partial class _20261213185528_AddPokerHistory : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "PokerActions",
            columns: table => new
            {
                HandId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                SequenceNumber = table.Column<int>(type: "int", nullable: false),
                OccuredAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                PlayerId = table.Column<int>(type: "int", nullable: true),
                PlayerName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Stage = table.Column<int>(type: "int", nullable: false),
                Action = table.Column<int>(type: "int", nullable: false),
                Chips = table.Column<int>(type: "int", nullable: false),
                PotAfter = table.Column<int>(type: "int", nullable: false),
                IsAllIn = table.Column<bool>(type: "bit", nullable: false),
                CommunityCards = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PokerActions", x => new { x.HandId, x.SequenceNumber });
            });

        migrationBuilder.CreateTable(
            name: "PokerHands",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                StartedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                FinishedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                FinalPot = table.Column<int>(type: "int", nullable: true),
                Result = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PokerHands", x => x.Id);
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "PokerActions");

        migrationBuilder.DropTable(
            name: "PokerHands");
    }
}
