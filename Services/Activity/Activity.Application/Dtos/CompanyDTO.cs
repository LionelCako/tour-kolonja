
namespace Activity.Application.Dtos
{
    public record CompanyDTO(
        Guid Id,
        string Name,
        string Description,
        string Logo,
        List<CompanyActivityDTO> CompanyActivities,
        List<CompanyTypeRelDTO> CompanyTypes,
        string? ContactEmail,
        string? ContactPhone,
        string? ContactWebsite
    );
}
