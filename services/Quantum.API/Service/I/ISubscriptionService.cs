using DocumentFormat.OpenXml.Wordprocessing;
using Quantum.API.DbContext.Table;
using Quantum.API.Models.Response;

namespace Quantum.API.Service.I
{
    public interface ISubscriptionService
    {
        Task<IEnumerable<UserSubscription>> GetSubscriptionDetails(DateTime? endDate);
    }
}
