
namespace Activity.Application.Dtos
{
    public record LocationDTO(
        Guid Id,
        string? Address,
        decimal Latitude,
        decimal Longitude,
        LocationTypeDTO LocationType,
        Guid LocationTypeId
    );
}
