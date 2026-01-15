using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Proiect_Udrea_Carina.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Chiriasi",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nume = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Chiriasi", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Proprietari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nume = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Telefon = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Proprietari", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Proprietati",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Adresa = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Pret = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Camere = table.Column<int>(type: "int", nullable: false),
                    ProprietarId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Proprietati", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Proprietati_Proprietari_ProprietarId",
                        column: x => x.ProprietarId,
                        principalTable: "Proprietari",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Contracte",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DataStart = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DataFinal = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ProprietateId = table.Column<int>(type: "int", nullable: false),
                    ChiriasId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Contracte", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Contracte_Chiriasi_ChiriasId",
                        column: x => x.ChiriasId,
                        principalTable: "Chiriasi",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Contracte_Proprietati_ProprietateId",
                        column: x => x.ProprietateId,
                        principalTable: "Proprietati",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Plati",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Suma = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DataPlatii = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ContractInchiereId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Plati", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Plati_Contracte_ContractInchiereId",
                        column: x => x.ContractInchiereId,
                        principalTable: "Contracte",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Contracte_ChiriasId",
                table: "Contracte",
                column: "ChiriasId");

            migrationBuilder.CreateIndex(
                name: "IX_Contracte_ProprietateId",
                table: "Contracte",
                column: "ProprietateId");

            migrationBuilder.CreateIndex(
                name: "IX_Plati_ContractInchiereId",
                table: "Plati",
                column: "ContractInchiereId");

            migrationBuilder.CreateIndex(
                name: "IX_Proprietati_ProprietarId",
                table: "Proprietati",
                column: "ProprietarId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Plati");

            migrationBuilder.DropTable(
                name: "Contracte");

            migrationBuilder.DropTable(
                name: "Chiriasi");

            migrationBuilder.DropTable(
                name: "Proprietati");

            migrationBuilder.DropTable(
                name: "Proprietari");
        }
    }
}
