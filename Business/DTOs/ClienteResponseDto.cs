namespace MasterLoyalty.Business.DTOs
{
   public class ClienteResponseDto
   {
      public int ClienteId { get; set; }
      public string Nombre { get; set; } = string.Empty;
      public string Apellidos { get; set; } = string.Empty;
      public string Direccion { get; set; } = string.Empty;
      public string Correo { get; set; } = string.Empty;
      public DateTime FechaRegistro { get; set; }
   }
}