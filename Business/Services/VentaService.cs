using MasterLoyalty.Business.DTOs;
using MasterLoyalty.Business.Interfaces;
using MasterLoyalty.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace MasterLoyalty.Business.Services
{
   public class VentaService : IVentaService
   {
      private readonly MasterLoyaltyDbContext _context;

      public VentaService(MasterLoyaltyDbContext context)
      {
         _context = context;
      }

      public async Task<List<VentaResponseDto>> GetAllAsync()
      {
         return await _context.VentaHistorial
             .AsNoTracking()
             .OrderByDescending(v => v.Fecha)
             .Select(v => new VentaResponseDto
             {
                VentaId = v.VentaId,
                ClienteId = v.ClienteId,
                NombreCliente = v.NombreCliente,
                CorreoCliente = v.CorreoCliente,
                ArticuloId = v.ArticuloId,
                CodigoArticulo = v.CodigoArticulo,
                DescripcionArticulo = v.DescripcionArticulo,
                TiendaId = v.TiendaId,
                Sucursal = v.Sucursal,
                Fecha = v.Fecha,
                Cantidad = v.Cantidad,
                PrecioUnitario = v.PrecioUnitario,
                Total = v.Total
             })
             .ToListAsync();
      }
   }
}
