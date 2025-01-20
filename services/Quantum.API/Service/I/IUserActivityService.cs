using Quantum.API.Models.Request;
using Quantum.API.Models.Response;

namespace Quantum.API.Service.I
{
    public interface IUserActivityService
    {
        Task<IEnumerable<UserActivityResponce>> GetAllUserActivity();
        Task<IEnumerable<UserActivityResponce>> GetAllUserActivityByUserId(int id);
    }
}
