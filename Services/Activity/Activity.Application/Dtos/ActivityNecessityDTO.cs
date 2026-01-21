
namespace Activity.Application.Dtos
{
    public record ActivityNecessityDTO(
        Guid Id,
        Guid ActivityId,
        string Title,
        string Description
    );
}
