using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProjetoFinalDSIICrud.Migrations
{
    /// <inheritdoc />
    public partial class MigracaoPartida : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TB_PARTIDAS",
                columns: table => new
                {
                    IdPartida = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdCampeonato = table.Column<int>(type: "int", nullable: false),
                    IdEquipe1 = table.Column<int>(type: "int", nullable: false),
                    IdEquipe2 = table.Column<int>(type: "int", nullable: false),
                    Rodada = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    DataHora = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PlacarEquipe1 = table.Column<int>(type: "int", nullable: true),
                    PlacarEquipe2 = table.Column<int>(type: "int", nullable: true),
                    IdVencedor = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TB_PARTIDAS", x => x.IdPartida);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TB_PARTIDAS");
        }
    }
}
