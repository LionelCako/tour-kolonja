
namespace Activity.Domain.Events.Companies
{
    public record CompanyCreatedEvent(Models.Company company) : IDomainEvent;
}
