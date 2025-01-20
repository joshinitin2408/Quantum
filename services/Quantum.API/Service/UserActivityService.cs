using Quantum.API.Models.Response;
using Quantum.API.Repository.I;
using Quantum.API.Service.I;

namespace Quantum.API.Service
{
    public class UserActivityService: IUserActivityService
    {
        private readonly IUserActivityRepository _userActivityRepository;
        public UserActivityService(IUserActivityRepository userActivityRepository)
        {
            _userActivityRepository= userActivityRepository;
        }
        public Task<IEnumerable<UserActivityResponce>> GetAllUserActivity()
        {
            return _userActivityRepository.GetAllUserActivity();
        }

        public Task<IEnumerable<UserActivityResponce>> GetAllUserActivityByUserId(int id)
        {
            return _userActivityRepository.GetAllUserActivityByUserId(id);
        }

    }
}
