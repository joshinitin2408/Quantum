using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Quantum.API.DbContext;
using Quantum.API.Models.Request;
using Quantum.API.Repository.I;

namespace Quantum.API.Repository
{
    public class AuthRepository: IAuthRepository
    {
        private readonly QuantumContext _context;
        public AuthRepository(QuantumContext context) 
        {
            _context = context;
        }
        public async Task<UserResponse?> GetUserByUsername(string email)
        {
            if (string.IsNullOrEmpty(email))
                throw new ArgumentException("Email cannot be null or empty.", nameof(email));

            try
            {
                var sqlParameters = new[]
                {
            new SqlParameter("@Email", email)
        };

                // Fetch the User entity
                var result = _context.Users
                    .FromSqlRaw("EXEC GetUserByEmail @Email", sqlParameters)
                    .AsNoTracking()
                    .AsEnumerable()
                    .FirstOrDefault();

                // Map the User entity to UserResponse
                if (result != null)
                {
                    return new UserResponse
                    {
                        Id = result.Id,
                        Username = result.Username,
                        Password = result.Password,
                        PasswordSalt = result.PasswordSalt,
                        Role = result.Role,
                        CreatedAt = result.CreatedAt,
                        CreatedBy = result.CreatedBy
                    };
                }

                return null;
            }
            catch (Exception ex)
            {
                // Log the exception
                throw new Exception("Error fetching user by email.", ex);
            }
        }

        public async Task<bool> AddUser(UserRequest user)
        {
            if (user == null)
                throw new ArgumentNullException(nameof(user));

            try
            {
                var sqlParameters = new[]
                {
                    new SqlParameter("@Username", user.Username ?? (object)DBNull.Value),
                    new SqlParameter("@Password", user.Password ?? (object)DBNull.Value),
                    new SqlParameter("@PasswordSalt", user.PasswordSalt ?? (object)DBNull.Value),
                    new SqlParameter("@Role", user.Role ?? (object)DBNull.Value),
                    new SqlParameter("@CreatedBy", user.CreatedBy ?? (object)DBNull.Value)
                };

                var result = await _context.Database.ExecuteSqlRawAsync(
                    "EXEC AddUser @Username, @Password, @PasswordSalt, @Role, @CreatedBy", sqlParameters);

                return result > 0;
            }
            catch (SqlException ex)
            {
                // Log exception
                throw new Exception("Error adding user to the database.", ex);
            }
        }
    }
}
