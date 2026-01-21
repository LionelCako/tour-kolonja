
namespace Activity.Application.Dtos
{
    public record ActivityRatingDTO
    (
        Guid Id,
        Guid ActivityId,
        int UserId,
        string Description,
        float Rating
    );
}
