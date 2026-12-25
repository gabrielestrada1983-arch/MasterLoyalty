using MasterLoyalty.Entitys.Models;

namespace MasterLoyalty.Business.Interfaces
{
   public interface ICarritoService
   {
      Task<Carrito> ObtenerOCrearAsync(
          int clienteId,
          int tiendaId
      );

      Task<Carrito?> ObtenerAsync(
          int clienteId,
          int tiendaId
      );

      Task<bool> AgregarArticuloAsync(
          int clienteId,
          int tiendaId,
          int articuloId,
          int cantidad
      );

      Task<bool> EliminarArticuloAsync(
          int clienteId,
          int tiendaId,
          int articuloId
      );

      Task<bool> FinalizarCompraAsync(
          int clienteId,
          int tiendaId
      );
   }
}