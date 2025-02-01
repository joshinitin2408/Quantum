using Quantum.API.Models.Request;
using Quantum.API.Models.Response;

namespace Quantum.API.Service.I
{
    public interface IUserActivityService
    {
        Task<IEnumerable<UserActivityResponce>> GetAllUserActivity();
        Task<PagedResult<UserActivityResponce>> GetAllUserActivityWithPagination(string search, string sortColumn, string sortOrder, int pageNumber, int pageSize);
        Task<IEnumerable<UserActivityResponce>> GetAllUserActivityByUserId(int id);
    }
}
