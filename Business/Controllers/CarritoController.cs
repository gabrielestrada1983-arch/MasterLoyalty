using System.Security.Claims;
using MasterLoyalty.Business.DTOs;
using MasterLoyalty.Business.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MasterLoyalty.Business.Controllers
{
   [ApiController]
   [Route("api/[controller]")]
   [Authorize]
   public class CarritoController : ControllerBase
   {
      private readonly ICarritoService _carritoService;

      public CarritoController(ICarritoService carritoService)
      {
         _carritoService = carritoService;
      }

      private bool TryObtenerClienteId(out int clienteId)
      {
         return int.TryParse(
             User.FindFirstValue(ClaimTypes.NameIdentifier),
             out clienteId
         );
      }

      [HttpPost]
      public async Task<IActionResult> ObtenerOCrear(
          CarritoTiendaRequestDto request)
      {
         if (!TryObtenerClienteId(out int clienteId))
            return Unauthorized();

         if (request.TiendaId <= 0)
            return BadRequest(new { mensaje = "Sucursal inválida." });

         try
         {
            var carrito = await _carritoService.ObtenerOCrearAsync(
                clienteId,
                request.TiendaId
            );

            return Ok(new
            {
               carrito.CarritoId,
               carrito.ClienteId,
               carrito.TiendaId,
               carrito.FechaCreacion,
               carrito.Estado
            });
         }
         catch (InvalidOperationException ex)
         {
            return BadRequest(new { mensaje = ex.Message });
         }
      }

      [HttpGet]
      public async Task<IActionResult> Obtener(int tiendaId)
      {
         if (!TryObtenerClienteId(out int clienteId))
            return Unauthorized();

         if (tiendaId <= 0)
            return BadRequest(new { mensaje = "Sucursal inválida." });

         var carrito = await _carritoService.ObtenerAsync(
             clienteId,
             tiendaId
         );

         if (carrito == null)
            return NotFound(new { mensaje = "No existe un carrito activo." });

         return Ok(new
         {
            carrito.CarritoId,
            carrito.ClienteId,
            carrito.TiendaId,
            carrito.FechaCreacion,
            carrito.Estado,
            Detalles = carrito.Detalles.Select(d => new
            {
               d.CarritoDetalleId,
               d.ArticuloId,
               d.Articulo.Codigo,
               d.Articulo.Descripcion,
               d.Articulo.Imagen,
               d.Cantidad,
               d.PrecioUnitario,
               Subtotal = d.Cantidad * d.PrecioUnitario
            })
         });
      }

      [HttpPost("articulos")]
      public async Task<IActionResult> AgregarArticulo(
          CarritoArticuloRequestDto request)
      {
         if (!TryObtenerClienteId(out int clienteId))
            return Unauthorized();

         if (request.TiendaId <= 0 ||
             request.ArticuloId <= 0 ||
             request.Cantidad <= 0)
         {
            return BadRequest(new
            {
               mensaje = "Los datos del artículo son inválidos."
            });
         }

         var agregado = await _carritoService.AgregarArticuloAsync(
             clienteId,
             request.TiendaId,
             request.ArticuloId,
             request.Cantidad
         );

         if (!agregado)
         {
            return BadRequest(new
            {
               mensaje = "No fue posible agregar el artículo. Verifica las existencias."
            });
         }

         return Ok(new
         {
            mensaje = "Artículo agregado al carrito."
         });
      }

      [HttpDelete("articulos/{articuloId:int}")]
      public async Task<IActionResult> EliminarArticulo(
          int articuloId,
          int tiendaId)
      {
         if (!TryObtenerClienteId(out int clienteId))
            return Unauthorized();

         if (articuloId <= 0 || tiendaId <= 0)
            return BadRequest(new { mensaje = "Datos inválidos." });

         var eliminado = await _carritoService.EliminarArticuloAsync(
             clienteId,
             tiendaId,
             articuloId
         );

         if (!eliminado)
            return NotFound(new
            {
               mensaje = "No se encontró el artículo en el carrito."
            });

         return NoContent();
      }

      [HttpPost("finalizar")]
      public async Task<IActionResult> FinalizarCompra(
          CarritoTiendaRequestDto request)
      {
         if (!TryObtenerClienteId(out int clienteId))
            return Unauthorized();

         if (request.TiendaId <= 0)
            return BadRequest(new { mensaje = "Sucursal inválida." });

         var finalizada = await _carritoService.FinalizarCompraAsync(
             clienteId,
             request.TiendaId
         );

         if (!finalizada)
         {
            return BadRequest(new
            {
               mensaje = "No fue posible finalizar la compra. Verifica el carrito y las existencias."
            });
         }

         return Ok(new
         {
            mensaje = "Compra realizada correctamente."
         });
      }
   }
}
