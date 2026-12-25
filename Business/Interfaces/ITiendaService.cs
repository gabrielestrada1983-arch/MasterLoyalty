using MasterLoyalty.Entitys.Models;

namespace MasterLoyalty.Business.Interfaces
{
   public interface ITiendaService
   {
      Task<List<Tienda>> GetAllAsync();

      Task<Tienda?> GetByIdAsync(int id);

      Task<Tienda> CreateAsync(Tienda tienda);

      Task<bool> UpdateAsync(Tienda tienda);

      Task<bool> DeleteAsync(int id);
   }
}