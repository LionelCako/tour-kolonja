
namespace Activity.Application.Dtos
{
    public record CompanyTypeRelDTO(
        Guid Id,
        Guid CompanyId,
        Guid CompanyTypeId
    );
}
