namespace PorcelainInventoryApp.Domain.Interfaces
{
    public interface IAuthService
    {
        bool Login(string username, string password);
    }
}
