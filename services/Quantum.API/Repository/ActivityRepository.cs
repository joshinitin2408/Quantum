using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Quantum.API.DbContext;
using Quantum.API.Models.Request;
using Quantum.API.Models.Response;
using Quantum.API.Repository.I;

namespace Quantum.API.Repository
{
    public class ActivityRepository : IActivityRepository
    {
        private readonly QuantumContext _context;

        public ActivityRepository(QuantumContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ActivityResponce>> GetAllActivity()
        {
            try
            {
                return await _context.ActivityResponce
                    .FromSqlRaw("EXEC GetAllActivity")
                    .AsNoTracking()
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                // Log the exception
                throw new Exception("Error fetching all activities.", ex);
            }
        }

        public async Task<ActivityResponce?> GetActivityById(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Id must be greater than zero.", nameof(id));

            try
            {
                var sqlParameters = new[]
                {
            new SqlParameter("@Id", id)
        };

                return _context.ActivityResponce
                    .FromSqlRaw("EXEC GetActivityById @Id", sqlParameters)
                    .AsEnumerable() // Execute the stored procedure and fetch data into memory
                    .FirstOrDefault(); // Perform LINQ operation in memory
            }
            catch (Exception ex)
            {
                // Log the exception
                throw new Exception("Error fetching activity by ID.", ex);
            }
        }


        public async Task AddEditActivity(ActivityRequest user)
        {
            ArgumentNullException.ThrowIfNull(user, nameof(user));

            try
            {
                var sqlParameters = new[]
                {
                    new SqlParameter("@ActivityID", user.ActivityID),
                    new SqlParameter("@ActivityName", user.ActivityName ?? (object)DBNull.Value),
                    new SqlParameter("@PriceForActivity", user.PriceForActivity ?? (object)DBNull.Value),
                    new SqlParameter("@CreatedBy", user.CreatedBy ?? (object)DBNull.Value)
                };

                await _context.Database.ExecuteSqlRawAsync(
                    "EXEC AddEditActivity @ActivityID, @ActivityName, @PriceForActivity, @CreatedBy", sqlParameters);
            }
            catch (SqlException ex)
            {
                // Log exception
                throw new Exception("Error adding or editing activity.", ex);
            }
        }

        public async Task DeleteActivity(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Id must be greater than zero.", nameof(id));

            try
            {
                var sqlParameters = new SqlParameter("@Id", id);

                await _context.Database.ExecuteSqlRawAsync("EXEC DeleteActivity @Id", sqlParameters);
            }
            catch (SqlException ex)
            {
                // Log exception
                throw new Exception("Error deleting activity.", ex);
            }
        }
    }
}
