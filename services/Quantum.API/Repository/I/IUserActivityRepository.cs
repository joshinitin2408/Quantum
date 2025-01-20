using Quantum.API.Models.Request;
using Quantum.API.Models.Response;

namespace Quantum.API.Repository.I
{
    public interface IUserActivityRepository
    {
        Task<IEnumerable<UserActivityResponce>> GetAllUserActivity();
        Task<IEnumerable<UserActivityResponce>> GetAllUserActivityByUserId(int id);

    }
}
