using Quantum.API.Models.Request;

namespace Quantum.API.Service.I
{
    public interface IUserService
    {
        Task<IEnumerable<UserResponse>> GetAllUsers();
        Task<UserResponse> GetUserById(int id);
        Task AddEditUser(UserRequest user);
        Task DeleteUser(int id);
    }
}
