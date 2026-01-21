using Activity.Domain.Events.Activities;

namespace Activity.Application.Services.Activities.EventHandlers
{
    public class ActivityUpdatedEventHandler(ILogger<ActivityUpdatedEventHandler> logger) : INotificationHandler<ActivityUpdatedEvent>
    {
        public Task Handle(ActivityUpdatedEvent notification, CancellationToken cancellationToken)
        {
            logger.LogInformation("Update Domain Event handled");

            return Task.CompletedTask;
        }
    }
}
