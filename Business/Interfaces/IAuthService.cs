namespace MasterLoyalty.Business.Interfaces
{
   public interface IAuthService
   {
      Task<string?> LoginAsync(string correo, string password);
   }
}