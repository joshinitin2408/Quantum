using Quantum.API.Models.Request;

namespace Quantum.API.Service.I
{
    public interface IAuthService
    {
        Task<bool> SignUp(UserRequest user);
        Task<UserResponse?> Login(string email, string password);
    }
}
