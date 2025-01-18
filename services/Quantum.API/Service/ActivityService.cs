using Quantum.API.HelperFunctions;
using Quantum.API.Models.Request;
using Quantum.API.Models.Response;
using Quantum.API.Repository;
using Quantum.API.Repository.I;
using Quantum.API.Service.I;

namespace Quantum.API.Service
{
    public class ActivityService : IActivityService
    {
        private readonly IActivityRepository _activityRepository;
        public ActivityService(IActivityRepository activityRepository)
        {
            _activityRepository = activityRepository;
        }
        public Task<IEnumerable<ActivityResponce>> GetAllActivity()
        {
            return _activityRepository.GetAllActivity();
        }

        public Task<ActivityResponce> GetActivityById(int id)
        {
            return _activityRepository.GetActivityById(id);
        }

        public Task AddEditActivity(ActivityRequest user)
        {
            return _activityRepository.AddEditActivity(user);
        }

        public Task DeleteActivity(int id)
        {
            return _activityRepository.DeleteActivity(id);
        }
    }
}
