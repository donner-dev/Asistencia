using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Asistencia_DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class AgregarSyncUUIDAsistencias : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "SyncUUID",
                table: "AsistenciasDiarias",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "SyncUUID",
                table: "AsistenciasClases",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_AsistenciasDiarias_SyncUUID",
                table: "AsistenciasDiarias",
                column: "SyncUUID",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AsistenciasClases_SyncUUID",
                table: "AsistenciasClases",
                column: "SyncUUID",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_AsistenciasDiarias_SyncUUID",
                table: "AsistenciasDiarias");

            migrationBuilder.DropIndex(
                name: "IX_AsistenciasClases_SyncUUID",
                table: "AsistenciasClases");

            migrationBuilder.DropColumn(
                name: "SyncUUID",
                table: "AsistenciasDiarias");

            migrationBuilder.DropColumn(
                name: "SyncUUID",
                table: "AsistenciasClases");
        }
    }
}
