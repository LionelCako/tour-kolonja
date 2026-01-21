
namespace Activity.Domain.Events.Companies
{
    public record CompanyUpdatedEvent(Models.Company company) : IDomainEvent;
}
