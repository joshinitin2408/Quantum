namespace Quantum.API.Models.Response
{
    public class PagedResult<T>  // Add <T> to make it generic
    {
        public IEnumerable<T> Data { get; set; } = new List<T>();
        public int TotalCount { get; set; }
    }
}
