using Quantum.API.Models.Request;
using Quantum.API.Models.Response;

namespace Quantum.API.Service.I
{
    public interface IActivityService
    {
        Task<IEnumerable<ActivityResponce>> GetAllActivity();
        Task<ActivityResponce> GetActivityById(int id);
        Task AddEditActivity(ActivityRequest user);
        Task DeleteActivity(int id);
    }
}

