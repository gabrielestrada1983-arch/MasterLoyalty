using MasterLoyalty.Business.Interfaces;
using MasterLoyalty.Entitys.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace MasterLoyalty.Business.Controllers
{
   [ApiController]
   [Route("api/[controller]")]
   public class ArticuloController : ControllerBase
   {
      private readonly IArticuloService _articuloService;

      public ArticuloController(IArticuloService articuloService)
      {
         _articuloService = articuloService;
      }

      [HttpGet]
      public async Task<IActionResult> GetAll()
      {
         var articulos = await _articuloService.GetAllAsync();
         return Ok(articulos);
      }

      [HttpGet("{id}")]
      public async Task<IActionResult> GetById(int id)
      {
         var articulo = await _articuloService.GetByIdAsync(id);

         if (articulo == null)
            return NotFound();

         return Ok(articulo);
      }

      [Authorize(Roles = "Administrador")]
      [HttpPost]
      public async Task<IActionResult> Create(Articulo articulo)
      {
         var creado = await _articuloService.CreateAsync(articulo);

         return CreatedAtAction(
             nameof(GetById),
             new { id = creado.ArticuloId },
             creado
         );
      }

      [Authorize(Roles = "Administrador")]
      [HttpPut("{id}")]
      public async Task<IActionResult> Update(int id, Articulo articulo)
      {
         if (id != articulo.ArticuloId)
            return BadRequest("El identificador no coincide.");

         var actualizado = await _articuloService.UpdateAsync(articulo);

         if (!actualizado)
            return NotFound();

         return NoContent();
      }

      [Authorize(Roles = "Administrador")]
      [HttpDelete("{id}")]
      public async Task<IActionResult> Delete(int id)
      {
         var eliminado = await _articuloService.DeleteAsync(id);

         if (!eliminado)
            return NotFound();

         return NoContent();
      }

      [HttpGet("{id}/inventario")]
      public async Task<IActionResult> ObtenerInventario(int id)
      {
         var articulo = await _articuloService.GetByIdAsync(id);

         if (articulo == null)
            return NotFound(new { mensaje = "Artículo no encontrado." });

         var inventario = await _articuloService
             .ObtenerInventarioPorArticuloAsync(id);

         return Ok(inventario.Select(i => new
         {
            i.ArticuloId,
            i.TiendaId,
            Sucursal = i.Tienda.Sucursal,
            i.Stock,
            i.Fecha
         }));
      }

      [Authorize(Roles = "Administrador")]
      [HttpPut("{id}/inventario")]
      public async Task<IActionResult> AsignarInventario(
          int id,
          [FromBody] InventarioRequest request)
      {
         if (request.TiendaId <= 0 || request.Stock < 0)
            return BadRequest(new { mensaje = "Datos de inventario inválidos." });

         var actualizado = await _articuloService.AsignarInventarioAsync(
             id,
             request.TiendaId,
             request.Stock
         );

         if (!actualizado)
            return NotFound(new
            {
               mensaje = "No se encontró el artículo o la sucursal."
            });

         return Ok(new
         {
            mensaje = "Inventario actualizado correctamente."
         });
      }
   }

   public class InventarioRequest
   {
      public int TiendaId { get; set; }
      public int Stock { get; set; }
   }

}