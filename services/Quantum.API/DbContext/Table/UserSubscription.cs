using System.ComponentModel.DataAnnotations;

namespace Quantum.API.DbContext.Table
{
    public class UserSubscription
    {
        [Key]
        public int SubscriptionID { get; set; }
        public int UserID { get; set; }
        public string UserName { get; set; }
        public string SubscriptionPlan { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool IsActive { get; set; }
        public string PaymentMethod { get; set; }
        public decimal AmountPaid { get; set; }
    }
}
