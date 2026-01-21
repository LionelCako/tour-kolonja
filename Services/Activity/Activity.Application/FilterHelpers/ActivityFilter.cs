
namespace Activity.Application.FilterHelpers
{
    public class ActivityFilter
    {
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public float? MinDuration { get; set; }
        public float? MaxDuration { get; set; }
        public string OrderBy { get; set; } = "UpdatedAt";
        public string SortDirection { get; set; } = "DESC";
    }
}
