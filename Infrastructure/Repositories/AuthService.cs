using PorcelainInventoryApp.Domain.Interfaces;

namespace PorcelainInventoryApp.Infrastructure.Services
{
    public class AuthService : IAuthService
    {
        private readonly string validUsername = "admin";
        private readonly string validPassword = "1234";

        public bool Login(string username, string password)
        {
            return username == validUsername && password == validPassword;
        }
    }
}
