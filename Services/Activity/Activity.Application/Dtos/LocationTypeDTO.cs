
namespace Activity.Application.Dtos
{
    public record LocationTypeDTO(
        Guid Id,
        string Title,
        string Description,
        string? Color
    );
}
