using MasterLoyalty.Entitys.Models;

namespace MasterLoyalty.Business.Interfaces
{
   public interface IArticuloService
   {
      Task<List<Articulo>> GetAllAsync();

      Task<Articulo?> GetByIdAsync(int id);

      Task<Articulo> CreateAsync(Articulo articulo);

      Task<bool> UpdateAsync(Articulo articulo);

      Task<bool> DeleteAsync(int id);

      Task<List<ArticuloTienda>> ObtenerInventarioPorArticuloAsync(
          int articuloId
      );

      Task<bool> AsignarInventarioAsync(
          int articuloId,
          int tiendaId,
          int stock
      );
   }
}