using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Asistencia_BusinessLayer;
using Asistencia_DataAccessLayer.Models;
using Microsoft.IdentityModel.Tokens;

namespace Asistencia_BusinessLayer.Services;

public class TokenService : ITokenService {
  private readonly JwtSettings _jwtSettings;

  public TokenService(JwtSettings jwtSettings) {
    _jwtSettings = jwtSettings;
  }

  public string GenerarToken(Usuario usuario, IEnumerable<string> roles) {
    List<Claim> claims = new List<Claim>();
    claims.Add(new Claim(JwtRegisteredClaimNames.Sub, usuario.Id.ToString()));
    claims.Add(new Claim(JwtRegisteredClaimNames.Email, usuario.Email ?? ""));
    claims.AddRange(roles.Select(rol => new Claim("role", rol)));

    byte[] claveBytes = Encoding.UTF8.GetBytes(_jwtSettings.Key);
    SymmetricSecurityKey claveFirma = new SymmetricSecurityKey(claveBytes);
    SigningCredentials credenciales = new SigningCredentials(claveFirma, SecurityAlgorithms.HmacSha256);

    DateTime vencimiento = DateTime.UtcNow.AddHours(_jwtSettings.HorasValidez);

    JwtSecurityToken token = new JwtSecurityToken(
        issuer: _jwtSettings.Issuer,
        audience: _jwtSettings.Audience,
        claims: claims,
        expires: vencimiento,
        signingCredentials: credenciales);

    JwtSecurityTokenHandler manejador = new JwtSecurityTokenHandler();
    string tokenTexto = manejador.WriteToken(token);

    return tokenTexto;
  }
}