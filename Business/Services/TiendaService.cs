using MasterLoyalty.Business.Interfaces;
using MasterLoyalty.Data.Context;
using MasterLoyalty.Entitys.Models;
using Microsoft.EntityFrameworkCore;

namespace MasterLoyalty.Business.Services
{
   public class TiendaService : ITiendaService
   {
      private readonly MasterLoyaltyDbContext _context;

      public TiendaService(MasterLoyaltyDbContext context)
      {
         _context = context;
      }

      public async Task<List<Tienda>> GetAllAsync()
      {
         return await _context.Tiendas
             .AsNoTracking()
             .ToListAsync();
      }

      public async Task<Tienda?> GetByIdAsync(int id)
      {
         return await _context.Tiendas
             .AsNoTracking()
             .FirstOrDefaultAsync(t => t.TiendaId == id);
      }

      public async Task<Tienda> CreateAsync(Tienda tienda)
      {
         _context.Tiendas.Add(tienda);
         await _context.SaveChangesAsync();

         return tienda;
      }

      public async Task<bool> UpdateAsync(Tienda tienda)
      {
         var existente = await _context.Tiendas
             .FindAsync(tienda.TiendaId);

         if (existente == null)
            return false;

         existente.Sucursal = tienda.Sucursal;
         existente.Direccion = tienda.Direccion;

         await _context.SaveChangesAsync();

         return true;
      }

      public async Task<bool> DeleteAsync(int id)
      {
         var tienda = await _context.Tiendas.FindAsync(id);

         if (tienda == null)
            return false;

         _context.Tiendas.Remove(tienda);
         await _context.SaveChangesAsync();

         return true;
      }
   }
}