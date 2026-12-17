using Asistencia_DataAccessLayer.Models;
using Microsoft.AspNetCore.Identity;

namespace Asistencia_PresentationLayer.Seed;

public static class UsuariosIniciales {
  public static async Task CrearAsync(IServiceProvider servicios, IConfiguration configuracion) {
    using IServiceScope scope = servicios.CreateScope();
    RoleManager<RolIdentity> roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<RolIdentity>>();
    UserManager<Usuario> userManager = scope.ServiceProvider.GetRequiredService<UserManager<Usuario>>();

    foreach (string roleName in new[] { "Admin", "Preceptor", "Docente" }) {
      if (!await roleManager.RoleExistsAsync(roleName)) {
        IdentityResult roleResult = await roleManager.CreateAsync(new RolIdentity { Name = roleName });
        EnsureSuccess(roleResult, $"No se pudo crear el rol {roleName}.");
      }
    }

    string? adminEmail = ReadSeedValue(configuracion, "Seed:AdminEmail", "SEED_ADMIN_EMAIL");
    string? adminPassword = ReadSeedValue(configuracion, "Seed:AdminPassword", "SEED_ADMIN_PASSWORD");
    string? preceptorEmail = ReadSeedValue(configuracion, "Seed:PreceptorEmail", "SEED_PRECEPTOR_EMAIL");
    string? preceptorPassword = ReadSeedValue(configuracion, "Seed:PreceptorPassword", "SEED_PRECEPTOR_PASSWORD");
    if (string.IsNullOrWhiteSpace(adminEmail) || string.IsNullOrWhiteSpace(adminPassword)
        || string.IsNullOrWhiteSpace(preceptorEmail) || string.IsNullOrWhiteSpace(preceptorPassword)) {
      ILogger logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger(nameof(UsuariosIniciales));
      logger.LogWarning(
          "Se omite la creación de usuarios iniciales: configure Seed__AdminEmail, Seed__AdminPassword, "
          + "Seed__PreceptorEmail y Seed__PreceptorPassword (también se aceptan los nombres SEED_* equivalentes). "
          + "La API continuará sin crear las cuentas iniciales.");
      return;
    }

    await EnsureSeedUser(userManager, adminEmail, adminPassword, "Admin", "Admin", "Sistema");
    await EnsureSeedUser(userManager, preceptorEmail, preceptorPassword, "Preceptor", "Preceptor", "Sistema");
  }

  private static string? ReadSeedValue(IConfiguration configuracion, string key, string legacyKey) {
    string? value = configuracion[key];
    return string.IsNullOrWhiteSpace(value) ? configuracion[legacyKey] : value;
  }

  private static async Task EnsureSeedUser(
      UserManager<Usuario> userManager, string email, string password, string role, string nombre, string apellido) {
    if (await userManager.FindByEmailAsync(email) is not null)
      return;

    Usuario user = new() {
      UserName = email.Trim(),
      Email = email.Trim(),
      Nombre = nombre,
      Apellido = apellido,
      Activo = true
    };
    IdentityResult createResult = await userManager.CreateAsync(user, password);
    EnsureSuccess(createResult, $"No se pudo crear el usuario inicial {email}.");

    IdentityResult roleResult = await userManager.AddToRoleAsync(user, role);
    EnsureSuccess(roleResult, $"No se pudo asignar el rol {role} al usuario inicial {email}.");
  }

  private static void EnsureSuccess(IdentityResult result, string message) {
    if (!result.Succeeded)
      throw new InvalidOperationException($"{message} {string.Join(" ", result.Errors.Select(error => error.Description))}");
  }
}