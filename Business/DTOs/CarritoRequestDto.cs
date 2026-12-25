namespace MasterLoyalty.Business.DTOs
{
   public class CarritoTiendaRequestDto
   {
      public int TiendaId { get; set; }
   }

   public class CarritoArticuloRequestDto
   {
      public int TiendaId { get; set; }
      public int ArticuloId { get; set; }
      public int Cantidad { get; set; }
   }
}