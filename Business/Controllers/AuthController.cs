using MasterLoyalty.Business.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace MasterLoyalty.Business.Controllers
{
   [ApiController]
   [Route("api/[controller]")]
   public class AuthController : ControllerBase
   {
      private readonly IAuthService _authService;

      public AuthController(IAuthService authService)
      {
         _authService = authService;
      }

      public class LoginRequest
      {
         public string Correo { get; set; } = string.Empty;
         public string Password { get; set; } = string.Empty;
      }

      [HttpPost("login")]
      public async Task<IActionResult> Login(LoginRequest request)
      {
         if (string.IsNullOrWhiteSpace(request.Correo) ||
             string.IsNullOrWhiteSpace(request.Password))
         {
            return BadRequest(new
            {
               mensaje = "El correo y la contraseña son obligatorios."
            });
         }

         var token = await _authService.LoginAsync(
             request.Correo,
             request.Password
         );

         if (token == null)
         {
            return Unauthorized(new
            {
               mensaje = "Credenciales incorrectas."
            });
         }

         return Ok(new
         {
            mensaje = "Inicio de sesión exitoso.",
            token
         });
      }
   }
}