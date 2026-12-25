using MasterLoyalty.Business.Interfaces;
using MasterLoyalty.Data.Context;
using MasterLoyalty.Entitys.Models;
using Microsoft.EntityFrameworkCore;

namespace MasterLoyalty.Business.Services
{
   public class ClienteService : IClienteService
   {
      private readonly MasterLoyaltyDbContext _context;

      public ClienteService(MasterLoyaltyDbContext context)
      {
         _context = context;
      }

      public async Task<List<Cliente>> GetAllAsync()
      {
         return await _context.Clientes
             .AsNoTracking()
             .ToListAsync();
      }

      public async Task<Cliente?> GetByIdAsync(int id)
      {
         return await _context.Clientes
             .AsNoTracking()
             .FirstOrDefaultAsync(c => c.ClienteId == id);
      }

      public async Task<Cliente> CreateAsync(Cliente cliente)
      {
         _context.Clientes.Add(cliente);
         await _context.SaveChangesAsync();

         return cliente;
      }

      public async Task<bool> UpdateAsync(Cliente cliente)
      {
         var existente = await _context.Clientes
             .FindAsync(cliente.ClienteId);

         if (existente == null)
            return false;

         existente.Nombre = cliente.Nombre;
         existente.Apellidos = cliente.Apellidos;
         existente.Direccion = cliente.Direccion;
         existente.Correo = cliente.Correo;

         await _context.SaveChangesAsync();

         return true;
      }

      public async Task<bool> DeleteAsync(int id)
      {
         var cliente = await _context.Clientes.FindAsync(id);

         if (cliente == null)
            return false;

         _context.Clientes.Remove(cliente);
         await _context.SaveChangesAsync();

         return true;
      }
   }
}