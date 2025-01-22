using Quantum.API.DbContext.Table;

namespace Quantum.API.Repository.I
{
    public interface ISubscriptionRepository
    {
        Task<IEnumerable<UserSubscription>> GetSubscriptionDetails(DateTime? endDate);
    }
}
