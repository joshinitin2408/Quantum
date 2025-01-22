using DocumentFormat.OpenXml.Wordprocessing;
using Quantum.API.DbContext.Table;
using Quantum.API.Models.Response;
using Quantum.API.Repository;
using Quantum.API.Repository.I;
using Quantum.API.Service.I;

namespace Quantum.API.Service
{
    public class SubscriptionService: ISubscriptionService
    {
        private readonly ISubscriptionRepository _subscriptionRepository;
        public SubscriptionService(ISubscriptionRepository subscriptionRepository)
        {
            _subscriptionRepository = subscriptionRepository;
        }
        public Task<IEnumerable<UserSubscription>> GetSubscriptionDetails(DateTime? endDate)
        {
            return _subscriptionRepository.GetSubscriptionDetails(endDate);
        }
    }
}
