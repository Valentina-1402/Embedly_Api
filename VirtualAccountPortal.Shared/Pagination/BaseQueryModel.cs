using VirtualAccountPortal.Shared.Constants;

namespace VirtualAccountPortal.Shared.Pagination
{
    public class BaseQueryModel
    {
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }

    public class QueryModel : BaseQueryModel
    {
        public string? Filter { get; set; } 
        public string? Keyword { get; set; } 
    }

    public class BaseSearchDateModel
    {
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }

    public class Query
    {
        public string? Filter { get; set; } 
    }
}