using System;

namespace MasterLoyalty.Entitys.Models
{
   public class ArticuloTienda
   {
      public int ArticuloTiendaId { get; set; }

      public int ArticuloId { get; set; }

      public int TiendaId { get; set; }

      public DateTime Fecha { get; set; }

      public int Stock { get; set; }

      public Articulo Articulo { get; set; } = null!;

      public Tienda Tienda { get; set; } = null!;
   }
}