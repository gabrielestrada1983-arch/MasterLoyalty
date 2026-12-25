using MasterLoyalty.Business.DTOs;
using MasterLoyalty.Business.Interfaces;
using MasterLoyalty.Entitys.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;


namespace MasterLoyalty.Business.Controllers
{
   [Authorize(Roles = "Administrador")]
   [ApiController]
   [Route("api/[controller]")]
   public class ClienteController : ControllerBase
   {
      private readonly IClienteService _clienteService;
      private readonly IRegistroService _registroService;

      public ClienteController(
          IClienteService clienteService,
          IRegistroService registroService)
      {
         _clienteService = clienteService;
         _registroService = registroService;
      }

      [HttpGet]
      public async Task<IActionResult> GetAll()
      {
         var clientes = await _clienteService.GetAllAsync();

         var respuesta = clientes.Select(c => new ClienteResponseDto
         {
            ClienteId = c.ClienteId,
            Nombre = c.Nombre,
            Apellidos = c.Apellidos,
            Direccion = c.Direccion,
            Correo = c.Correo,
            FechaRegistro = c.FechaRegistro
         });

         return Ok(respuesta);
      }

      [HttpGet("{id}")]
      public async Task<IActionResult> GetById(int id)
      {
         var cliente = await _clienteService.GetByIdAsync(id);

         if (cliente == null)
            return NotFound();

         var respuesta = new ClienteResponseDto
         {
            ClienteId = cliente.ClienteId,
            Nombre = cliente.Nombre,
            Apellidos = cliente.Apellidos,
            Direccion = cliente.Direccion,
            Correo = cliente.Correo,
            FechaRegistro = cliente.FechaRegistro
         };

         return Ok(respuesta);
      }

      [HttpPost]
      public async Task<IActionResult> Create(RegistroController.RegistroRequest request)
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

            var respuesta = new ClienteResponseDto
            {
               ClienteId = creado.ClienteId,
               Nombre = creado.Nombre,
               Apellidos = creado.Apellidos,
               Direccion = creado.Direccion,
               Correo = creado.Correo,
               FechaRegistro = creado.FechaRegistro
            };

            return CreatedAtAction(
                nameof(GetById),
                new { id = creado.ClienteId },
                respuesta
            );
         }
         catch (InvalidOperationException ex)
         {
            return Conflict(new { mensaje = ex.Message });
         }
      }

      [HttpPut("{id}")]
      public async Task<IActionResult> Update(int id, Cliente cliente)
      {
         if (id != cliente.ClienteId)
            return BadRequest("El identificador no coincide.");

         var actualizado = await _clienteService.UpdateAsync(cliente);

         if (!actualizado)
            return NotFound();

         return NoContent();
      }

      [HttpDelete("{id}")]
      public async Task<IActionResult> Delete(int id)
      {
         var eliminado = await _clienteService.DeleteAsync(id);

         if (!eliminado)
            return NotFound();

         return NoContent();
      }

   }
}