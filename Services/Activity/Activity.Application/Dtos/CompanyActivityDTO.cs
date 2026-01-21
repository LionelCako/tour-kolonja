
namespace Activity.Application.Dtos
{
    public record CompanyActivityDTO(
        Guid Id,
        Guid CompanyId,
        Guid ActivityId,
        Guid? LocationId,
        float? DurationInHours,
        string Name,
        string Description,
        ActivityStatus ActivityStatus,
        List<CompanyActivityProvidingDTO> CompanyActivityProvidings

    );
}
