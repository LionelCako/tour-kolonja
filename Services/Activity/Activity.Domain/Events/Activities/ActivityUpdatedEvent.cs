
namespace Activity.Domain.Events.Activities
{
    public record ActivityUpdatedEvent(Models.Activity activity)
        : IDomainEvent;
}
