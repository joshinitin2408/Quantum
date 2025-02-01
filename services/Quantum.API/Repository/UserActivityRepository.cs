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
        public async Task<PagedResult<UserActivityResponce>> GetAllUserActivityWithPagination(string search, string sortColumn, string sortOrder, int pageNumber, int pageSize)
        {
            try
            {
                var totalRecordsParam = new SqlParameter
                {
                    ParameterName = "@TotalRecords",
                    SqlDbType = System.Data.SqlDbType.Int,
                    Direction = System.Data.ParameterDirection.Output
                };

                var userActivities = await _context.UserActivityResponce
                    .FromSqlRaw("EXEC GetAllUserActivityWithPagination @Search, @SortColumn, @SortOrder, @PageNumber, @PageSize, @TotalRecords OUTPUT",
                        new SqlParameter("@Search", string.IsNullOrEmpty(search) ? (object)DBNull.Value : search),
                        new SqlParameter("@SortColumn", string.IsNullOrEmpty(sortColumn) ? "Username" : sortColumn),
                        new SqlParameter("@SortOrder", string.IsNullOrEmpty(sortOrder) ? "ASC" : sortOrder),
                        new SqlParameter("@PageNumber", pageNumber <= 0 ? 1 : pageNumber),
                        new SqlParameter("@PageSize", pageSize <= 0 ? 10 : pageSize),
                        totalRecordsParam)
                    .AsNoTracking()
                    .ToListAsync();

                int totalRecords = (int)totalRecordsParam.Value;

                return new PagedResult<UserActivityResponce>
                {
                    Data = userActivities,
                    TotalCount = totalRecords
                };
            }
            catch (Exception ex)
            {
                throw new Exception("Error fetching user activities.", ex);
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