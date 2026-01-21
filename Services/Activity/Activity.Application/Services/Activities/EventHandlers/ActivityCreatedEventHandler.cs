using Activity.Domain.Events.Activities;

namespace Activity.Application.Services.Activities.EventHandlers
{
    public class ActivityCreatedEventHandler(ILogger<ActivityCreatedEventHandler> logger)
        : INotificationHandler<ActivityCreatedEvent>
    {
        public Task Handle(ActivityCreatedEvent notification, CancellationToken cancellationToken)
        {
            logger.LogInformation("ActivityCreatedEvent handled");
            return Task.CompletedTask;
        }
    }
}
