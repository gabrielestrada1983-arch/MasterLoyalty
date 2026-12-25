using MasterLoyalty.Business.Interfaces;
using MasterLoyalty.Entitys.Models;
using Microsoft.AspNetCore.Mvc;

namespace MasterLoyalty.Business.Controllers
{
   [ApiController]
   [Route("api/[controller]")]
   public class RegistroController : ControllerBase
   {
      private readonly IRegistroService _registroService;

      public RegistroController(IRegistroService registroService)
      {
         _registroService = registroService;
      }

      public class RegistroRequest
      {
         public string Nombre { get; set; } = string.Empty;
         public string Apellidos { get; set; } = string.Empty;
         public string Direccion { get; set; } = string.Empty;
         public string Correo { get; set; } = string.Empty;
         public string Password { get; set; } = string.Empty;
      }

      [HttpPost]
      public async Task<IActionResult> Registrar(RegistroRequest request)
      {
         if (string.IsNullOrWhiteSpace(request.Nombre) ||
             string.IsNullOrWhiteSpace(request.Apellidos) ||
             string.IsNullOrWhiteSpace(request.Correo) ||
             string.IsNullOrWhiteSpace(request.Password))
         {
            return BadRequest(new
            {
               mensaje = "Todos los campos obligatorios deben completarse."
            });
         }

         var cliente = new Cliente
         {
            Nombre = request.Nombre,
            Apellidos = request.Apellidos,
            Direccion = request.Direccion,
            Correo = request.Correo
         };

         try
         {
            var creado = await _registroService.RegistrarAsync(
                cliente,
                request.Password
            );

            return Created("", new
            {
               creado.ClienteId,
               creado.Nombre,
               creado.Apellidos,
               creado.Correo,
               mensaje = "Cliente registrado correctamente."
            });
         }
         catch (InvalidOperationException ex)
         {
            return Conflict(new { mensaje = ex.Message });
         }
      }
   }
}