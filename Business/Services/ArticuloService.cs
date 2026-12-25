
using System.Data;
using MasterLoyalty.Business.Interfaces;
using MasterLoyalty.Data.Context;
using MasterLoyalty.Entitys.Models;
using Microsoft.EntityFrameworkCore;

namespace MasterLoyalty.Business.Services
{
   public class ArticuloService : IArticuloService
   {
      private readonly MasterLoyaltyDbContext _context;

      public ArticuloService(MasterLoyaltyDbContext context)
      {
         _context = context;
      }

      public async Task<List<Articulo>> GetAllAsync()
      {
         return await _context.Articulos
             .AsNoTracking()
             .ToListAsync();
      }

      public async Task<Articulo?> GetByIdAsync(int id)
      {
         return await _context.Articulos
             .AsNoTracking()
             .FirstOrDefaultAsync(a => a.ArticuloId == id);
      }

      public async Task<Articulo> CreateAsync(Articulo articulo)
      {
         // El inventario se asigna posteriormente por sucursal.
         articulo.Stock = 0;

         _context.Articulos.Add(articulo);
         await _context.SaveChangesAsync();

         return articulo;
      }

      public async Task<bool> UpdateAsync(Articulo articulo)
      {
         var existente = await _context.Articulos
             .FindAsync(articulo.ArticuloId);

         if (existente == null)
            return false;

         existente.Codigo = articulo.Codigo;
         existente.Descripcion = articulo.Descripcion;
         existente.Precio = articulo.Precio;
         existente.Imagen = articulo.Imagen;

         // El stock global no se modifica directamente.

         await _context.SaveChangesAsync();

         return true;
      }

      public async Task<bool> DeleteAsync(int id)
      {
         var articulo = await _context.Articulos.FindAsync(id);

         if (articulo == null)
            return false;

         _context.Articulos.Remove(articulo);
         await _context.SaveChangesAsync();

         return true;
      }

      public async Task<List<ArticuloTienda>>
          ObtenerInventarioPorArticuloAsync(int articuloId)
      {
         return await _context.ArticuloTienda
             .AsNoTracking()
             .Include(a => a.Tienda)
             .Where(a => a.ArticuloId == articuloId)
             .OrderBy(a => a.TiendaId)
             .ToListAsync();
      }

      public async Task<bool> AsignarInventarioAsync(
          int articuloId,
          int tiendaId,
          int stock)
      {
         if (stock < 0)
            return false;

         await using var transaction =
             await _context.Database.BeginTransactionAsync(
                 IsolationLevel.Serializable);

         var articulo = await _context.Articulos
             .FirstOrDefaultAsync(a => a.ArticuloId == articuloId);

         if (articulo == null)
            return false;

         var tiendaExiste = await _context.Tiendas
             .AnyAsync(t => t.TiendaId == tiendaId);

         if (!tiendaExiste)
            return false;

         var inventario = await _context.ArticuloTienda
             .FirstOrDefaultAsync(a =>
                 a.ArticuloId == articuloId &&
                 a.TiendaId == tiendaId);

         if (inventario == null)
         {
            inventario = new ArticuloTienda
            {
               ArticuloId = articuloId,
               TiendaId = tiendaId,
               Stock = stock
            };

            _context.ArticuloTienda.Add(inventario);
         }
         else
         {
            inventario.Stock = stock;
         }

         await _context.SaveChangesAsync();

         articulo.Stock = await _context.ArticuloTienda
             .Where(a => a.ArticuloId == articuloId)
             .SumAsync(a => a.Stock);

         await _context.SaveChangesAsync();
         await transaction.CommitAsync();

         return true;
      }
   }
}
