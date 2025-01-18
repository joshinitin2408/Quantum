using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Quantum.API.DbContext;
using Quantum.API.Models.Request;
using Quantum.API.Repository.I;
using System;

namespace Quantum.API.Repository
{
    public class UserRepository: IUserRepository
    {
        private readonly QuantumContext _context;

        public UserRepository(QuantumContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<UserResponse>> GetAllUsers()
        {
            try
            {
                var result = await _context.Users
                    .FromSqlRaw("EXEC GetAllUsers")
                    .AsNoTracking()
                    .ToListAsync();

                // Map the List<User> to List<UserResponse>
                return result.Select(user => new UserResponse
                {
                    Id = user.Id,
                    Username = user.Username,
                    Password = user.Password,
                    PasswordSalt = user.PasswordSalt,
                    Role = user.Role,
                    CreatedAt = user.CreatedAt,
                    CreatedBy = user.CreatedBy
                }).ToList();
            }
            catch (Exception ex)
            {
                // Log the exception
                throw new Exception("Error fetching all users.", ex);
            }
        }

        public async Task<UserResponse?> GetUserById(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Id must be greater than zero.", nameof(id));

            try
            {
                var sqlParameters = new[]
                {
            new SqlParameter("@Id", id)
        };

                // Execute stored procedure and fetch the result
                var user = _context.Users
                    .FromSqlRaw("EXEC GetUserById @Id", sqlParameters)
                    .AsNoTracking()
                    .AsEnumerable() // Bring data into memory
                    .FirstOrDefault(); // Use synchronous FirstOrDefault here

                // Map to UserResponse
                return user == null ? null : new UserResponse
                {
                    Id = user.Id,
                    Username = user.Username,
                    Password = user.Password,
                    PasswordSalt = user.PasswordSalt,
                    Role = user.Role,
                    CreatedAt = user.CreatedAt,
                    CreatedBy = user.CreatedBy
                };
            }
            catch (Exception ex)
            {
                // Log the exception (use a proper logging framework)
                throw new Exception("Error fetching user by ID.", ex);
            }
        }


        public async Task AddEditUser(UserRequest user)
        {
            if (user == null)
                throw new ArgumentNullException(nameof(user));

            try
            {
                var sqlParameters = new[]
                {
            new SqlParameter("@Id", user.Id),
            new SqlParameter("@Username", user.Username ?? (object)DBNull.Value),
            new SqlParameter("@Password", user.Password ?? (object)DBNull.Value),
            new SqlParameter("@PasswordSalt", user.PasswordSalt ?? (object)DBNull.Value),
            new SqlParameter("@Role", user.Role ?? (object)DBNull.Value),
            new SqlParameter("@CreatedBy", user.Role ?? (object)DBNull.Value)
        };

                await _context.Database.ExecuteSqlRawAsync(
                    "EXEC AddEditUser @Id, @Username, @Password, @PasswordSalt, @Role, @CreatedBy", sqlParameters);
            }
            catch (SqlException ex)
            {
                // Log exception
                throw new Exception("Error adding or editing user.", ex);
            }
        }

        public async Task DeleteUser(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Id must be greater than zero.", nameof(id));

            try
            {
                var sqlParameters = new[]
                {
            new SqlParameter("@Id", id)
        };

                await _context.Database.ExecuteSqlRawAsync(
                    "EXEC DeleteUser @Id", sqlParameters);
            }
            catch (SqlException ex)
            {
                // Log exception
                throw new Exception("Error deleting user.", ex);
            }
        }
    }
}
