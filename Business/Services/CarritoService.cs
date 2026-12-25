
using System.Data;
using MasterLoyalty.Business.Interfaces;
using MasterLoyalty.Data.Context;
using MasterLoyalty.Entitys.Models;
using Microsoft.EntityFrameworkCore;

namespace MasterLoyalty.Business.Services
{
   public class CarritoService : ICarritoService
   {
      private readonly MasterLoyaltyDbContext _context;

      public CarritoService(MasterLoyaltyDbContext context)
      {
         _context = context;
      }

      public async Task<Carrito> ObtenerOCrearAsync(
          int clienteId,
          int tiendaId)
      {
         var carrito = await _context.Carritos
             .Include(c => c.Detalles)
                 .ThenInclude(d => d.Articulo)
             .FirstOrDefaultAsync(c =>
                 c.ClienteId == clienteId &&
                 c.TiendaId == tiendaId &&
                 c.Estado == "Activo");

         if (carrito != null)
            return carrito;

         var tiendaExiste = await _context.Tiendas
             .AnyAsync(t => t.TiendaId == tiendaId);

         if (!tiendaExiste)
            throw new InvalidOperationException(
                "La sucursal no existe.");

         var clienteExiste = await _context.Clientes
             .AnyAsync(c => c.ClienteId == clienteId);

         if (!clienteExiste)
            throw new InvalidOperationException(
                "El cliente no existe.");

         carrito = new Carrito
         {
            ClienteId = clienteId,
            TiendaId = tiendaId,
            Estado = "Activo"
         };

         _context.Carritos.Add(carrito);
         await _context.SaveChangesAsync();

         return carrito;
      }

      public async Task<Carrito?> ObtenerAsync(
          int clienteId,
          int tiendaId)
      {
         return await _context.Carritos
             .AsNoTracking()
             .Include(c => c.Detalles)
                 .ThenInclude(d => d.Articulo)
             .Include(c => c.Tienda)
             .FirstOrDefaultAsync(c =>
                 c.ClienteId == clienteId &&
                 c.TiendaId == tiendaId &&
                 c.Estado == "Activo");
      }

      public async Task<bool> AgregarArticuloAsync(
          int clienteId,
          int tiendaId,
          int articuloId,
          int cantidad)
      {
         if (cantidad <= 0)
            return false;

         var inventario = await _context.ArticuloTienda
             .Include(a => a.Articulo)
             .FirstOrDefaultAsync(a =>
                 a.ArticuloId == articuloId &&
                 a.TiendaId == tiendaId);

         if (inventario == null ||
             inventario.Stock < cantidad ||
             inventario.Articulo.Stock < cantidad)
            return false;

         var carrito = await ObtenerOCrearAsync(
             clienteId,
             tiendaId);

         var detalle = carrito.Detalles.FirstOrDefault(
             d => d.ArticuloId == articuloId);

         if (detalle != null)
         {
            if (inventario.Stock < detalle.Cantidad + cantidad ||
                inventario.Articulo.Stock < detalle.Cantidad + cantidad)
               return false;

            detalle.Cantidad += cantidad;
         }
         else
         {
            detalle = new CarritoDetalle
            {
               CarritoId = carrito.CarritoId,
               ArticuloId = articuloId,
               Cantidad = cantidad,
               PrecioUnitario = inventario.Articulo.Precio
            };

            _context.CarritoDetalle.Add(detalle);
         }

         await _context.SaveChangesAsync();

         return true;
      }

      public async Task<bool> EliminarArticuloAsync(
          int clienteId,
          int tiendaId,
          int articuloId)
      {
         var detalle = await _context.CarritoDetalle
             .Include(d => d.Carrito)
             .FirstOrDefaultAsync(d =>
                 d.ArticuloId == articuloId &&
                 d.Carrito.ClienteId == clienteId &&
                 d.Carrito.TiendaId == tiendaId &&
                 d.Carrito.Estado == "Activo");

         if (detalle == null)
            return false;

         _context.CarritoDetalle.Remove(detalle);
         await _context.SaveChangesAsync();

         return true;
      }

      public async Task<bool> FinalizarCompraAsync(
          int clienteId,
          int tiendaId)
      {
         await using var transaction =
             await _context.Database.BeginTransactionAsync(
                 IsolationLevel.Serializable);

         var carrito = await _context.Carritos
             .Include(c => c.Detalles)
             .FirstOrDefaultAsync(c =>
                 c.ClienteId == clienteId &&
                 c.TiendaId == tiendaId &&
                 c.Estado == "Activo");

         if (carrito == null || !carrito.Detalles.Any())
            return false;

         foreach (var detalle in carrito.Detalles)
         {
            var inventario = await _context.ArticuloTienda
                .FirstOrDefaultAsync(a =>
                    a.ArticuloId == detalle.ArticuloId &&
                    a.TiendaId == tiendaId);

            var articulo = await _context.Articulos
                .FirstOrDefaultAsync(a =>
                    a.ArticuloId == detalle.ArticuloId);

            if (inventario == null ||
                articulo == null ||
                detalle.Cantidad <= 0 ||
                inventario.Stock < detalle.Cantidad ||
                articulo.Stock < detalle.Cantidad)
            {
               return false;
            }

            inventario.Stock -= detalle.Cantidad;
            articulo.Stock -= detalle.Cantidad;

            _context.ClienteArticulo.Add(
               new ClienteArticulo
               {
                  ClienteId = clienteId,
                  ArticuloId = detalle.ArticuloId,
                  TiendaId = tiendaId,
                  Cantidad = detalle.Cantidad,
                  PrecioUnitario = detalle.PrecioUnitario,
                  Fecha = DateTime.Now
               });
         }

         carrito.Estado = "Finalizado";

         await _context.SaveChangesAsync();
         await transaction.CommitAsync();

         return true;
      }
   }
}
