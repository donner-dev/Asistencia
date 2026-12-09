using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Asistencia_DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class AgregarActivoADocenteYAsignacion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Email",
                table: "Docentes");

            migrationBuilder.AddColumn<bool>(
                name: "Activo",
                table: "Docentes",
                type: "boolean",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Docentes_Usuarios_UsuarioId",
                table: "Docentes",
                column: "UsuarioId",
                principalTable: "Usuarios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Docentes_Usuarios_UsuarioId",
                table: "Docentes");

            migrationBuilder.DropColumn(
                name: "Activo",
                table: "Docentes");

            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "Docentes",
                type: "text",
                nullable: false,
                defaultValue: "");
        }
    }
}
