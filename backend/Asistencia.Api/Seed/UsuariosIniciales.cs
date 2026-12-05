using Asistencia_BusinessLayer.Services;
using Asistencia_DataAccessLayer.Models;
using Asistencia_DataAccessLayer.Models.enums;
using Asistencia_DataAccessLayer.Repositories;

namespace Asistencia_PresentationLayer.Seed;

public static class UsuariosIniciales {
  public static void Crear(IServiceProvider servicios, IConfiguration configuracion) {
    using (IServiceScope scope = servicios.CreateScope()) {
      IUsuarioRepository usuarioRepository =
          scope.ServiceProvider.GetRequiredService<IUsuarioRepository>();
      IPasswordService passwordService =
          scope.ServiceProvider.GetRequiredService<IPasswordService>();

      List<Usuario> existentes = usuarioRepository.ObtenerTodos();

      if (existentes.Count > 0) {
        return;   // ya hay usuarios: no se hace nada
      }

      string? adminEmail = configuracion["Seed:AdminEmail"];
      string? adminPassword = configuracion["Seed:AdminPassword"];
      string? preceptorEmail = configuracion["Seed:PreceptorEmail"];
      string? preceptorPassword = configuracion["Seed:PreceptorPassword"];

      if (adminEmail == null || adminPassword == null ||
          preceptorEmail == null || preceptorPassword == null) {
        throw new InvalidOperationException(
            "Faltan los datos de la sección Seed en los secretos.");
      }

      Usuario admin = new Usuario();
      admin.Email = adminEmail;
      admin.PasswordHash = passwordService.Hashear(adminPassword);
      admin.Rol = RolUsuario.Admin;
      admin.Nombre = "Admin";
      admin.Apellido = "Sistema";
      admin.Activo = true;

      Usuario preceptor = new Usuario();
      preceptor.Email = preceptorEmail;
      preceptor.PasswordHash = passwordService.Hashear(preceptorPassword);
      preceptor.Rol = RolUsuario.Preceptor;
      preceptor.Nombre = "Preceptor";
      preceptor.Apellido = "Sistema";
      preceptor.Activo = true;

      usuarioRepository.Agregar(admin);
      usuarioRepository.Agregar(preceptor);
      usuarioRepository.Guardar();
    }
  }
}