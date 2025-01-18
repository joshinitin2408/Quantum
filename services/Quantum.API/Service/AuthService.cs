using Quantum.API.HelperFunctions;
using Quantum.API.Models.Request;
using Quantum.API.Repository.I;
using Quantum.API.Service.I;

namespace Quantum.API.Service
{
    public class AuthService: IAuthService
    {
        private readonly IAuthRepository _authRepository;

        public AuthService(IAuthRepository authRepository)
        {
            _authRepository = authRepository;
        }
        public async Task<bool> SignUp(UserRequest user)
        {
            // Check if the user already exists
            var existingUser = await _authRepository.GetUserByUsername(user.Username);
            if (existingUser != null)
                return false;

            // Hash password
            var (hashedPassword, salt) = AuthHelper.HashPassword(user.Password);
            user.Password = hashedPassword;
            user.PasswordSalt = salt;

            // Save user to database
            return await _authRepository.AddUser(user);
        }

        public async Task<UserResponse?> Login(string email, string password)
        {
            var user = await _authRepository.GetUserByUsername(email);
            if (user == null)
                return null;

            // Verify password
            var isPasswordValid = AuthHelper.VerifyPassword(password, user.Password, user.PasswordSalt);
            return isPasswordValid ? user : null;
        }
    }
}

