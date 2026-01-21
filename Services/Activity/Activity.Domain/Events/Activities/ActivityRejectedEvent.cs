
namespace Activity.Domain.Events.Activities
{
    public record ActivityRejectedEvent(Models.Activity Activity) : IDomainEvent;
}
