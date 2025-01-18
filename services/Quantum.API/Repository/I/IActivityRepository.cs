using Quantum.API.Models.Request;
using Quantum.API.Models.Response;

namespace Quantum.API.Repository.I
{
    public interface IActivityRepository
    {
        Task<IEnumerable<ActivityResponce>> GetAllActivity();
        Task<ActivityResponce?> GetActivityById(int id);
        Task AddEditActivity(ActivityRequest user);
        Task DeleteActivity(int id);

    }
}
