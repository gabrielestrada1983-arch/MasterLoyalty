using MasterLoyalty.Business.Interfaces;
using MasterLoyalty.Entitys.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace MasterLoyalty.Business.Controllers
{
   [ApiController]
   [Route("api/[controller]")]
   public class TiendaController : ControllerBase
   {
      private readonly ITiendaService _tiendaService;

      public TiendaController(ITiendaService tiendaService)
      {
         _tiendaService = tiendaService;
      }

      [HttpGet]
      public async Task<IActionResult> GetAll()
      {
         var tiendas = await _tiendaService.GetAllAsync();
         return Ok(tiendas);
      }

      [HttpGet("{id}")]
      public async Task<IActionResult> GetById(int id)
      {
         var tienda = await _tiendaService.GetByIdAsync(id);

         if (tienda == null)
            return NotFound();

         return Ok(tienda);
      }

      [Authorize(Roles = "Administrador")]
      [HttpPost]
      public async Task<IActionResult> Create(Tienda tienda)
      {
         var creada = await _tiendaService.CreateAsync(tienda);

         return CreatedAtAction(
             nameof(GetById),
             new { id = creada.TiendaId },
             creada
         );
      }

      [Authorize(Roles = "Administrador")]
      [HttpPut("{id}")]
      public async Task<IActionResult> Update(int id, Tienda tienda)
      {
         if (id != tienda.TiendaId)
            return BadRequest("El identificador no coincide.");

         var actualizado = await _tiendaService.UpdateAsync(tienda);

         if (!actualizado)
            return NotFound();

         return NoContent();
      }

      [Authorize(Roles = "Administrador")]
      [HttpDelete("{id}")]
      public async Task<IActionResult> Delete(int id)
      {
         var eliminado = await _tiendaService.DeleteAsync(id);

         if (!eliminado)
            return NotFound();

         return NoContent();
      }
   }
}