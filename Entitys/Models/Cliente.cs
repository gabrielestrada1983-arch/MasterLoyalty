using System;
using System.Collections.Generic;

namespace MasterLoyalty.Entitys.Models
{
   public class Cliente
   {
      public int ClienteId { get; set; }

      public string Nombre { get; set; } = string.Empty;

      public string Apellidos { get; set; } = string.Empty;

      public string Direccion { get; set; } = string.Empty;

      public string Correo { get; set; } = string.Empty;

      public string PasswordHash { get; set; } = string.Empty;
      public string Rol { get; set; } = "Cliente";

      public DateTime FechaRegistro { get; set; }

      public ICollection<Carrito> Carritos { get; set; } = new List<Carrito>();

      public ICollection<ClienteArticulo> Compras { get; set; } = new List<ClienteArticulo>();
   }
}