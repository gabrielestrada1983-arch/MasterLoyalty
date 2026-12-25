using MasterLoyalty.Business.DTOs;

namespace MasterLoyalty.Business.Interfaces
{
   public interface IVentaService
   {
      Task<List<VentaResponseDto>> GetAllAsync();
   }
}
