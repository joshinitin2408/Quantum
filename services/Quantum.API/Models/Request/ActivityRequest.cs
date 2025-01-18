namespace Quantum.API.Models.Request
{
    public class ActivityRequest
    {
        public int ActivityID { get; set; }
        public string ActivityName { get; set; }
        public string PriceForActivity { get; set; }
        public string CreatedBy { get; set; }
    }
}
