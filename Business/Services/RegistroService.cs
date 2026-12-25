using MasterLoyalty.Business.Interfaces;
using MasterLoyalty.Data.Context;
using MasterLoyalty.Entitys.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace MasterLoyalty.Business.Services
{
   public class RegistroService : IRegistroService
   {
      private readonly MasterLoyaltyDbContext _context;
      private readonly PasswordHasher<string> _passwordHasher;

      public RegistroService(MasterLoyaltyDbContext context)
      {
         _context = context;
         _passwordHasher = new PasswordHasher<string>();
      }

      public async Task<Cliente> RegistrarAsync(
          Cliente cliente,
          string password)
      {
         bool correoExiste = await _context.Clientes
             .AnyAsync(c => c.Correo == cliente.Correo);

         if (correoExiste)
            throw new InvalidOperationException(
                "El correo electrónico ya está registrado."
            );

         cliente.PasswordHash = _passwordHasher.HashPassword(
             cliente.Correo,
             password
         );

         cliente.FechaRegistro = DateTime.UtcNow;
         cliente.Rol = "Cliente";

         _context.Clientes.Add(cliente);

         await _context.SaveChangesAsync();

         return cliente;
      }
   }
}