
namespace Activity.Domain.Events.Activities
{
    public record ActivityActiveEvent(Models.Activity Activity) : IDomainEvent;
}
