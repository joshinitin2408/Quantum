using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Quantum.API.DbContext;
using Quantum.API.Models.Response;
using Quantum.API.Repository.I;

namespace Quantum.API.Repository
{
    public class UserActivityRepository: IUserActivityRepository
    {
        private readonly QuantumContext _context;
        public UserActivityRepository(QuantumContext context)
        {
            _context=context;
        }
        public async Task<IEnumerable<UserActivityResponce>> GetAllUserActivity()
        {
            try
            {
                return await _context.UserActivityResponce
                    .FromSqlRaw("EXEC GetAllUserActivity")
                    .AsNoTracking()
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                // Log the exception
                throw new Exception("Error fetching all activities.", ex);
            }
        }

        //public async Task<IReadOnlyList<UserActivityResponce>> GetAllUserActivityByUserId(int id)
        public async Task<IEnumerable<UserActivityResponce>> GetAllUserActivityByUserId(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Id must be greater than zero.", nameof(id));
            }

            try
            {
                var sqlParameters = new[]
                {
                new SqlParameter("@Id", id)
        };

                var result = await _context.UserActivityResponce
                    .FromSqlRaw("EXEC GetAllUserActivityByUserId @Id", sqlParameters)
                    .AsNoTracking()
                    .ToListAsync();

                return result;
            }
            catch (SqlException ex)
            {
                // Log the exception with an appropriate logging framework
                // Example: _logger.LogError(ex, "Error fetching user activities for ID {Id}", id);
                throw new InvalidOperationException($"Error fetching user activities for ID {id}.", ex);
            }
        }
        
    }
}