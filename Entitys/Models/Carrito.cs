using System;
using System.Collections.Generic;

namespace MasterLoyalty.Entitys.Models
{
   public class Carrito
   {
      public int CarritoId { get; set; }

      public int ClienteId { get; set; }

      public int TiendaId { get; set; }

      public DateTime FechaCreacion { get; set; }

      public string Estado { get; set; } = "Activo";

      public Cliente Cliente { get; set; } = null!;

      public Tienda Tienda { get; set; } = null!;

      public ICollection<CarritoDetalle> Detalles { get; set; } = new List<CarritoDetalle>();
   }
}