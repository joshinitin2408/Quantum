using Quantum.API.HelperFunctions;
using Quantum.API.Models.Request;
using Quantum.API.Repository.I;
using Quantum.API.Service.I;

namespace Quantum.API.Service
{
    public class UserService: IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;

        }
        public Task<IEnumerable<UserResponse>> GetAllUsers()
        {
            return _userRepository.GetAllUsers();
        }

        public Task<UserResponse> GetUserById(int id)
        {
            return _userRepository.GetUserById(id);
        }

        public Task AddEditUser(UserRequest user)
        {
            var (hashedPassword, salt) = AuthHelper.HashPassword(user.Password);
            user.Password = hashedPassword;
            user.PasswordSalt = salt;
            return _userRepository.AddEditUser(user);
        }

        public Task DeleteUser(int id)
        {
            return _userRepository.DeleteUser(id);
        }
    }
}
