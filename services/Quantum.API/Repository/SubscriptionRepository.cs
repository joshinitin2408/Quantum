using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Quantum.API.DbContext;
using Quantum.API.DbContext.Table;
using Quantum.API.Models.Response;
using Quantum.API.Repository.I;
using System.Data;

namespace Quantum.API.Repository
{
    public class SubscriptionRepository: ISubscriptionRepository
    {
        private readonly QuantumContext _context;
        public SubscriptionRepository(QuantumContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<UserSubscription>> GetSubscriptionDetails(DateTime? endDate)
        {
            try
            {
                var sqlParameters = new[]
                {
                    new SqlParameter("@endDate", endDate)
                    //new SqlParameter("@endDate", SqlDbType.Date) { Value = endDate }
                };

                return await _context.UserSubscription
                    .FromSqlRaw("EXEC GetSubscriptionDetails @endDate", sqlParameters)
                    .AsNoTracking()
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                // Log the exception
                throw new Exception("Error fetching all activities.", ex);
            }
        }
    }
}
