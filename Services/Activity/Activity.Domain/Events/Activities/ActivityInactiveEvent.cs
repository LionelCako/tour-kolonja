
namespace Activity.Domain.Events.Activities
{
    public record ActivityInactiveEvent(Models.Activity activity) : IDomainEvent;
}
