using MasterLoyalty.Entitys.Models;

namespace MasterLoyalty.Business.Interfaces
{
   public interface IClienteService
   {
      Task<List<Cliente>> GetAllAsync();

      Task<Cliente?> GetByIdAsync(int id);

      Task<Cliente> CreateAsync(Cliente cliente);

      Task<bool> UpdateAsync(Cliente cliente);

      Task<bool> DeleteAsync(int id);
   }
}