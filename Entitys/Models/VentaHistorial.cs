namespace MasterLoyalty.Entitys.Models
{
   public class VentaHistorial
   {
      public int VentaId { get; set; }
      public int ClienteId { get; set; }
      public string NombreCliente { get; set; } = string.Empty;
      public string CorreoCliente { get; set; } = string.Empty;
      public int ArticuloId { get; set; }
      public string CodigoArticulo { get; set; } = string.Empty;
      public string DescripcionArticulo { get; set; } = string.Empty;
      public int? TiendaId { get; set; }
      public string? Sucursal { get; set; }
      public DateTime Fecha { get; set; }
      public int Cantidad { get; set; }
      public decimal PrecioUnitario { get; set; }
      public decimal Total { get; set; }
   }
}