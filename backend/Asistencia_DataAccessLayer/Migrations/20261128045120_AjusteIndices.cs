using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Asistencia_DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class AjusteIndices : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Usuarios_Id",
                table: "Usuarios");

            migrationBuilder.DropIndex(
                name: "IX_Materias_Id",
                table: "Materias");

            migrationBuilder.DropIndex(
                name: "IX_Docentes_Id",
                table: "Docentes");

            migrationBuilder.DropIndex(
                name: "IX_Alumnos_Id",
                table: "Alumnos");

            migrationBuilder.CreateIndex(
                name: "IX_Materias_Nombre",
                table: "Materias",
                column: "Nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Docentes_UsuarioId",
                table: "Docentes",
                column: "UsuarioId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Alumnos_Dni",
                table: "Alumnos",
                column: "Dni",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Materias_Nombre",
                table: "Materias");

            migrationBuilder.DropIndex(
                name: "IX_Docentes_UsuarioId",
                table: "Docentes");

            migrationBuilder.DropIndex(
                name: "IX_Alumnos_Dni",
                table: "Alumnos");

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_Id",
                table: "Usuarios",
                column: "Id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Materias_Id",
                table: "Materias",
                column: "Id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Docentes_Id",
                table: "Docentes",
                column: "Id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Alumnos_Id",
                table: "Alumnos",
                column: "Id",
                unique: true);
        }
    }
}
