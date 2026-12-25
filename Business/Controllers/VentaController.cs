using MasterLoyalty.Business.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MasterLoyalty.Business.Controllers
{
   [Authorize(Roles = "Administrador")]
   [ApiController]
   [Route("api/[controller]")]
   public class VentaController : ControllerBase
   {
      private readonly IVentaService _ventaService;

      public VentaController(IVentaService ventaService)
      {
         _ventaService = ventaService;
      }

      [HttpGet]
      public async Task<IActionResult> GetAll()
      {
         var ventas = await _ventaService.GetAllAsync();

         return Ok(ventas);
      }
   }
}
