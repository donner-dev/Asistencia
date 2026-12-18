using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Asistencia_DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class AgregarHistorialInconsistencias : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "InconsistenciasAtendidas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    AsistenciaClaseId = table.Column<int>(type: "integer", nullable: false),
                    Tipo = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    AsistenciaClaseModificadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    AsistenciaDiariaModificadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Accion = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    UsuarioId = table.Column<int>(type: "integer", nullable: false),
                    AtendidaEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InconsistenciasAtendidas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InconsistenciasAtendidas_AsistenciasClases_AsistenciaClaseId",
                        column: x => x.AsistenciaClaseId,
                        principalTable: "AsistenciasClases",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InconsistenciasAtendidas_Usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_InconsistenciasAtendidas_AsistenciaClaseId_Tipo_AsistenciaC~",
                table: "InconsistenciasAtendidas",
                columns: new[] { "AsistenciaClaseId", "Tipo", "AsistenciaClaseModificadoEn", "AsistenciaDiariaModificadoEn" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_InconsistenciasAtendidas_UsuarioId",
                table: "InconsistenciasAtendidas",
                column: "UsuarioId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "InconsistenciasAtendidas");
        }
    }
}
