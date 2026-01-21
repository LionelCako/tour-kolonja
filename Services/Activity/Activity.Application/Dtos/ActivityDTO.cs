
namespace Activity.Application.Dtos
{
    public class ActivityDTO
    {

        public Guid Id { get; set; }
        public Guid? LocationId { get; set; }
        public string Title { get; set; } = default!;
        public string Description { get; set; } = default!;
        public decimal Price { get; set; }
        public float? DurationInHours { get; set; }
        public float? AvgRating { get; set; }
        public int RatedBy { get; set; }
        public string? ActivityPhotoUrl { get; set; }
        public string? ActivityPhotoPublicId { get; set; }
        public ActivityStatus ActivityStatus { get; set; }
        public DateTime UpdatedAt { get; set; }
        public List<ActivityIncludeDTO> Includes { get; set; } = new();
        public List<ActivityNecessityDTO> Necessities { get; set; } = new();
        public List<ActivityRatingDTO> Ratings { get; set; } = new();
    }
}
