
namespace Activity.Application.Dtos
{
    public record ActivityIncludeDTO(
        Guid Id,
        Guid ActivityId,
        string Title,
        string Description,
        bool IsItenerary
    );
}
