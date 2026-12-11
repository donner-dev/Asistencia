using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Asistencia_DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class RefactorizarAsistenciaSepararTardanzaYRetiro : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<TimeOnly>(
                name: "HoraIngreso",
                table: "AsistenciasClases",
                type: "time without time zone",
                nullable: true);

            migrationBuilder.AddColumn<TimeOnly>(
                name: "HoraRetiro",
                table: "AsistenciasClases",
                type: "time without time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MotivoRetiro",
                table: "AsistenciasClases",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Tardanza",
                table: "AsistenciasClases",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "HoraIngreso",
                table: "AsistenciasClases");

            migrationBuilder.DropColumn(
                name: "HoraRetiro",
                table: "AsistenciasClases");

            migrationBuilder.DropColumn(
                name: "MotivoRetiro",
                table: "AsistenciasClases");

            migrationBuilder.DropColumn(
                name: "Tardanza",
                table: "AsistenciasClases");
        }
    }
}
