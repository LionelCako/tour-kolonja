
namespace Activity.Application.Dtos
{
    public class ActivityListedDTO
    {
        public Guid Id { get; set; }
        public Guid? LocationId { get; set; }
        public string Title { get; set; } = default!;
        public string Description { get; set; } = default!;
        public decimal Price { get; set; }
        public float? DurationInHours { get; set; }
        public float? AvgRating { get; set; }
        public int RatedBy { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string? ActivityPhotoUrl { get; set; }
        public string? ActivityPhotoPublicId { get; set; }
        public ActivityStatus ActivityStatus { get; set; }
    }
}
