namespace MasterLoyalty.Entitys.Models
{
   public class CarritoDetalle
   {
      public int CarritoDetalleId { get; set; }

      public int CarritoId { get; set; }

      public int ArticuloId { get; set; }

      public int Cantidad { get; set; }

      public decimal PrecioUnitario { get; set; }

      public Carrito Carrito { get; set; } = null!;

      public Articulo Articulo { get; set; } = null!;
   }
}