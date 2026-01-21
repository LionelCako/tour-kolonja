
namespace Activity.Application.Dtos
{
    public record CompanyActivityProvidingDTO(
        Guid Id,
        Guid CompanyActivityId,
        Guid ActivityNecessityId,
        bool IsProvided
    );
}
