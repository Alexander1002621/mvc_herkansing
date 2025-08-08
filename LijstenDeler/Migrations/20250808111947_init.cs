using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LijstenDeler.Migrations
{
    /// <inheritdoc />
    public partial class init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Groepen",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Naam = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AangemaaktOp = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Groepen", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Naam = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Voornaam = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Geboortedatum = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Geslacht = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AanmaakDatum = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TokenWachtwoord = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Lijstjes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Naam = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Beschrijving = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GebruikerId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    AangemaaktOp = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Lijstjes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Lijstjes_Users_GebruikerId",
                        column: x => x.GebruikerId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Events",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GroepId = table.Column<int>(type: "int", nullable: false),
                    Naam = table.Column<int>(type: "int", nullable: false),
                    Datum = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LotenActief = table.Column<bool>(type: "bit", nullable: false),
                    LijstjeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Events", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Events_Groepen_GroepId",
                        column: x => x.GroepId,
                        principalTable: "Groepen",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Events_Lijstjes_LijstjeId",
                        column: x => x.LijstjeId,
                        principalTable: "Lijstjes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "GebruikersGedeeld",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LijstjeId = table.Column<int>(type: "int", nullable: false),
                    GebruikerId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    GedeeldOp = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GebruikersGedeeld", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GebruikersGedeeld_Lijstjes_LijstjeId",
                        column: x => x.LijstjeId,
                        principalTable: "Lijstjes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_GebruikersGedeeld_Users_GebruikerId",
                        column: x => x.GebruikerId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "GroepLeden",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GroepId = table.Column<int>(type: "int", nullable: false),
                    CustomUserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    LijstjeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GroepLeden", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GroepLeden_Groepen_GroepId",
                        column: x => x.GroepId,
                        principalTable: "Groepen",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_GroepLeden_Lijstjes_LijstjeId",
                        column: x => x.LijstjeId,
                        principalTable: "Lijstjes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_GroepLeden_Users_CustomUserId",
                        column: x => x.CustomUserId,
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Items",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LijstjeId = table.Column<int>(type: "int", nullable: false),
                    Omschrijving = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Link = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FotoUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Prijs = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    AfgevinktDoor = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Items", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Items_Lijstjes_LijstjeId",
                        column: x => x.LijstjeId,
                        principalTable: "Lijstjes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Lotingen",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GeverId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    OntvangerId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    EventId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Lotingen", x => x.Id);
                    table.CheckConstraint("CK_Loting_GeverNietZichzelf", "[GeverId] <> [OntvangerId]");
                    table.ForeignKey(
                        name: "FK_Lotingen_Events_EventId",
                        column: x => x.EventId,
                        principalTable: "Events",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Lotingen_Users_GeverId",
                        column: x => x.GeverId,
                        principalTable: "Users",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Lotingen_Users_OntvangerId",
                        column: x => x.OntvangerId,
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Events_GroepId",
                table: "Events",
                column: "GroepId");

            migrationBuilder.CreateIndex(
                name: "IX_Events_LijstjeId",
                table: "Events",
                column: "LijstjeId");

            migrationBuilder.CreateIndex(
                name: "IX_GebruikersGedeeld_GebruikerId",
                table: "GebruikersGedeeld",
                column: "GebruikerId");

            migrationBuilder.CreateIndex(
                name: "IX_GebruikersGedeeld_LijstjeId_GebruikerId",
                table: "GebruikersGedeeld",
                columns: new[] { "LijstjeId", "GebruikerId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_GroepLeden_CustomUserId",
                table: "GroepLeden",
                column: "CustomUserId");

            migrationBuilder.CreateIndex(
                name: "IX_GroepLeden_GroepId_CustomUserId",
                table: "GroepLeden",
                columns: new[] { "GroepId", "CustomUserId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_GroepLeden_LijstjeId",
                table: "GroepLeden",
                column: "LijstjeId");

            migrationBuilder.CreateIndex(
                name: "IX_Items_LijstjeId",
                table: "Items",
                column: "LijstjeId");

            migrationBuilder.CreateIndex(
                name: "IX_Lijstjes_GebruikerId",
                table: "Lijstjes",
                column: "GebruikerId");

            migrationBuilder.CreateIndex(
                name: "IX_Lotingen_EventId_GeverId",
                table: "Lotingen",
                columns: new[] { "EventId", "GeverId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Lotingen_GeverId",
                table: "Lotingen",
                column: "GeverId");

            migrationBuilder.CreateIndex(
                name: "IX_Lotingen_OntvangerId",
                table: "Lotingen",
                column: "OntvangerId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GebruikersGedeeld");

            migrationBuilder.DropTable(
                name: "GroepLeden");

            migrationBuilder.DropTable(
                name: "Items");

            migrationBuilder.DropTable(
                name: "Lotingen");

            migrationBuilder.DropTable(
                name: "Events");

            migrationBuilder.DropTable(
                name: "Groepen");

            migrationBuilder.DropTable(
                name: "Lijstjes");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
