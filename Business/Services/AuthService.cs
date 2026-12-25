using MasterLoyalty.Business.Interfaces;
using MasterLoyalty.Business.Settings;
using MasterLoyalty.Data.Context;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace MasterLoyalty.Business.Services
{
   public class AuthService : IAuthService
   {
      private readonly MasterLoyaltyDbContext _context;
      private readonly JwtSettings _jwtSettings;
      private readonly PasswordHasher<string> _passwordHasher;

      public AuthService(
          MasterLoyaltyDbContext context,
          IOptions<JwtSettings> jwtOptions)
      {
         _context = context;
         _jwtSettings = jwtOptions.Value;
         _passwordHasher = new PasswordHasher<string>();
      }

      public async Task<string?> LoginAsync(
          string correo,
          string password)
      {
         var cliente = await _context.Clientes
             .AsNoTracking()
             .FirstOrDefaultAsync(c => c.Correo == correo);

         if (cliente == null)
            return null;

         var resultado = _passwordHasher.VerifyHashedPassword(
             correo,
             cliente.PasswordHash,
             password
         );

         if (resultado == PasswordVerificationResult.Failed)
            return null;

         var claims = new[]
         {
                new Claim(ClaimTypes.NameIdentifier,
                    cliente.ClienteId.ToString()),
                new Claim(ClaimTypes.Email, cliente.Correo),
                new Claim(ClaimTypes.Name,
                    $"{cliente.Nombre} {cliente.Apellidos}"),
                new Claim(ClaimTypes.Role, cliente.Rol)
            };

         var key = new SymmetricSecurityKey(
             Encoding.UTF8.GetBytes(_jwtSettings.SecretKey)
         );

         var credentials = new SigningCredentials(
             key,
             SecurityAlgorithms.HmacSha256
         );

         var token = new JwtSecurityToken(
             issuer: _jwtSettings.Issuer,
             audience: _jwtSettings.Audience,
             claims: claims,
             expires: DateTime.UtcNow.AddMinutes(
                 _jwtSettings.ExpirationInMinutes),
             signingCredentials: credentials
         );

         return new JwtSecurityTokenHandler().WriteToken(token);
      }
   }
}