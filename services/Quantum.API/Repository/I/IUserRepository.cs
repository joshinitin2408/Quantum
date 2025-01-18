using Quantum.API.Models.Request;

namespace Quantum.API.Repository.I
{
    public interface IUserRepository
    {
        Task<IEnumerable<UserResponse>> GetAllUsers();
        Task<UserResponse> GetUserById(int id);
        Task AddEditUser(UserRequest user);
        Task DeleteUser(int id);
    }
}
