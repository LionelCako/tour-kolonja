namespace Activity.Domain.Events.Activities
{
    public record ActivityCreatedEvent(Models.Activity activity) : IDomainEvent;
}
