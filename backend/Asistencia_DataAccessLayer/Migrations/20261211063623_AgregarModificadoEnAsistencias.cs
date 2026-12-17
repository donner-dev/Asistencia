using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Asistencia_DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class AgregarModificadoEnAsistencias : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ModalidadTraslado",
                table: "Alumnos");

            migrationBuilder.AddColumn<DateTime>(
                name: "ModificadoEn",
                table: "AsistenciasDiarias",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "ModificadoEn",
                table: "AsistenciasClases",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.CreateIndex(
                name: "IX_AsistenciasDiarias_CargadoPorUsuarioId",
                table: "AsistenciasDiarias",
                column: "CargadoPorUsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_AsistenciasClases_CargadoPorUsuarioId",
                table: "AsistenciasClases",
                column: "CargadoPorUsuarioId");

            migrationBuilder.AddForeignKey(
                name: "FK_AsistenciasClases_Usuarios_CargadoPorUsuarioId",
                table: "AsistenciasClases",
                column: "CargadoPorUsuarioId",
                principalTable: "Usuarios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AsistenciasDiarias_Usuarios_CargadoPorUsuarioId",
                table: "AsistenciasDiarias",
                column: "CargadoPorUsuarioId",
                principalTable: "Usuarios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AsistenciasClases_Usuarios_CargadoPorUsuarioId",
                table: "AsistenciasClases");

            migrationBuilder.DropForeignKey(
                name: "FK_AsistenciasDiarias_Usuarios_CargadoPorUsuarioId",
                table: "AsistenciasDiarias");

            migrationBuilder.DropIndex(
                name: "IX_AsistenciasDiarias_CargadoPorUsuarioId",
                table: "AsistenciasDiarias");

            migrationBuilder.DropIndex(
                name: "IX_AsistenciasClases_CargadoPorUsuarioId",
                table: "AsistenciasClases");

            migrationBuilder.DropColumn(
                name: "ModificadoEn",
                table: "AsistenciasDiarias");

            migrationBuilder.DropColumn(
                name: "ModificadoEn",
                table: "AsistenciasClases");

            migrationBuilder.AddColumn<int>(
                name: "ModalidadTraslado",
                table: "Alumnos",
                type: "integer",
                nullable: true);
        }
    }
}
