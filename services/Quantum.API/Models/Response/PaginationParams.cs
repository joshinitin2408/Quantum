namespace Quantum.API.Models.Response
{
    public class PaginationParams
    {
        public string? Search { get; set; }
        public string SortColumn { get; set; } = "Username";
        public string SortOrder { get; set; } = "ASC";
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
