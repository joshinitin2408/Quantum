using Quantum.API.Models.Request;

namespace Quantum.API.Repository.I
{
    public interface IAuthRepository
    {
        Task<UserResponse?> GetUserByUsername(string email);
        Task<bool> AddUser(UserRequest user);
    }
}
