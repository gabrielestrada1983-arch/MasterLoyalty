using System.Collections.Generic;

namespace MasterLoyalty.Entitys.Models
{
   public class Tienda
   {
      public int TiendaId { get; set; }

      public string Sucursal { get; set; } = string.Empty;

      public string Direccion { get; set; } = string.Empty;

      public ICollection<ArticuloTienda> ArticulosTiendas { get; set; } = new List<ArticuloTienda>();
   }
}