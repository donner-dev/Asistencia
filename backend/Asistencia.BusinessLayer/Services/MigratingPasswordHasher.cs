using Asistencia_DataAccessLayer.Models;
using Microsoft.AspNetCore.Identity;

namespace Asistencia_BusinessLayer.Services;

public sealed class MigratingPasswordHasher : IPasswordHasher<Usuario>
{
    private readonly PasswordHasher<Usuario> _identityHasher = new();

    public string HashPassword(Usuario user, string password)
    {
        return _identityHasher.HashPassword(user, password);
    }

    public PasswordVerificationResult VerifyHashedPassword(Usuario user, string hashedPassword, string providedPassword)
    {
        if (hashedPassword.StartsWith("$2a$", StringComparison.Ordinal)
            || hashedPassword.StartsWith("$2b$", StringComparison.Ordinal)
            || hashedPassword.StartsWith("$2y$", StringComparison.Ordinal))
        {
            try
            {
                return BCrypt.Net.BCrypt.Verify(providedPassword, hashedPassword)
                    ? PasswordVerificationResult.SuccessRehashNeeded
                    : PasswordVerificationResult.Failed;
            }
            catch (BCrypt.Net.SaltParseException)
            {
                return PasswordVerificationResult.Failed;
            }
        }

        return _identityHasher.VerifyHashedPassword(user, hashedPassword, providedPassword);
    }
}
