using MasterLoyalty.Entitys.Models;

namespace MasterLoyalty.Business.Interfaces
{
   public interface IRegistroService
   {
      Task<Cliente> RegistrarAsync(Cliente cliente, string password);
   }
}