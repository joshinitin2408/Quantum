namespace Quantum.API.Models.Response
{
    public class UserActivityResponce
    {
        public string Username { get; set; }
        public string ActivityName { get; set; }
        public string PriceForActivity { get; set; }
        public DateTime BookedAt { get; set; }        
    }
}
