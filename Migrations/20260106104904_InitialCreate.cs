using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AIES.Monitor.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Dispositivos",
                columns: table => new
                {
                    DispositivoId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Numero = table.Column<int>(type: "int", nullable: false),
                    Subestacao = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NomeDispositivo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EnderecoIP = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Ativo = table.Column<bool>(type: "bit", nullable: false),
                    DataCriacao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DataModificacao = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Dispositivos", x => x.DispositivoId);
                });

            migrationBuilder.CreateTable(
                name: "LogsMonitoramento",
                columns: table => new
                {
                    LogId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DispositivoId = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    TempoResposta = table.Column<int>(type: "int", nullable: true),
                    DataVerificacao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DescricaoStatus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DataRegistro = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LogsMonitoramento", x => x.LogId);
                    table.ForeignKey(
                        name: "FK_LogsMonitoramento_Dispositivos_DispositivoId",
                        column: x => x.DispositivoId,
                        principalTable: "Dispositivos",
                        principalColumn: "DispositivoId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "StatusAtualDispositivos",
                columns: table => new
                {
                    DispositivoId = table.Column<int>(type: "int", nullable: false),
                    StatusAtual = table.Column<int>(type: "int", nullable: false),
                    UltimaMudancaStatus = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TempoRespostaAtual = table.Column<int>(type: "int", nullable: true),
                    DataAtualizacao = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StatusAtualDispositivos", x => x.DispositivoId);
                    table.ForeignKey(
                        name: "FK_StatusAtualDispositivos_Dispositivos_DispositivoId",
                        column: x => x.DispositivoId,
                        principalTable: "Dispositivos",
                        principalColumn: "DispositivoId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TempoOffline",
                columns: table => new
                {
                    TempoOfflineId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DispositivoId = table.Column<int>(type: "int", nullable: false),
                    DataInicio = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DataFim = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DuracaoMinutos = table.Column<int>(type: "int", nullable: true),
                    Motivo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DataRegistro = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TempoOffline", x => x.TempoOfflineId);
                    table.ForeignKey(
                        name: "FK_TempoOffline_Dispositivos_DispositivoId",
                        column: x => x.DispositivoId,
                        principalTable: "Dispositivos",
                        principalColumn: "DispositivoId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Dispositivos_EnderecoIP",
                table: "Dispositivos",
                column: "EnderecoIP");

            migrationBuilder.CreateIndex(
                name: "IX_LogsMonitoramento_DispositivoId_DataVerificacao",
                table: "LogsMonitoramento",
                columns: new[] { "DispositivoId", "DataVerificacao" });

            migrationBuilder.CreateIndex(
                name: "IX_TempoOffline_DispositivoId_DataInicio",
                table: "TempoOffline",
                columns: new[] { "DispositivoId", "DataInicio" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LogsMonitoramento");

            migrationBuilder.DropTable(
                name: "StatusAtualDispositivos");

            migrationBuilder.DropTable(
                name: "TempoOffline");

            migrationBuilder.DropTable(
                name: "Dispositivos");
        }
    }
}
