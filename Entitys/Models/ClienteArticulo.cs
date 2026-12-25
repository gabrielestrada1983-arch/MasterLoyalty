using System;

namespace MasterLoyalty.Entitys.Models
{
   public class ClienteArticulo
   {
      public int ClienteArticuloId { get; set; }

      public int ClienteId { get; set; }

      public int ArticuloId { get; set; }
      public int? TiendaId { get; set; }

      public DateTime Fecha { get; set; }

      public int Cantidad { get; set; }

      public decimal PrecioUnitario { get; set; }

      public Cliente Cliente { get; set; } = null!;

      public Articulo Articulo { get; set; } = null!;
      public Tienda? Tienda { get; set; }
   }
}