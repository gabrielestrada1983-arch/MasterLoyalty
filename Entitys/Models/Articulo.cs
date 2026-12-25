using System.Collections.Generic;

namespace MasterLoyalty.Entitys.Models
{
   public class Articulo
   {
      public int ArticuloId { get; set; }

      public string Codigo { get; set; } = string.Empty;

      public string Descripcion { get; set; } = string.Empty;

      public decimal Precio { get; set; }

      public string? Imagen { get; set; }

      public int Stock { get; set; }

      public ICollection<ArticuloTienda> ArticulosTiendas { get; set; } = new List<ArticuloTienda>();

      public ICollection<ClienteArticulo> Compras { get; set; } = new List<ClienteArticulo>();

      public ICollection<CarritoDetalle> CarritosDetalles { get; set; } = new List<CarritoDetalle>();
   }
}