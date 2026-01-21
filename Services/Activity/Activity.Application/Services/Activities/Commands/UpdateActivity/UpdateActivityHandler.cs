namespace Activity.Application.Services.Activities.Commands.UpdateActivity
{
    public class UpdateActivityCommandHandler(IApplicationDbContext context)
        : ICommandHandler<UpdateActivityCommand, UpdateActivityResult>
    {
        public async Task<UpdateActivityResult> Handle(UpdateActivityCommand command, CancellationToken cancellationToken)
        {
            var activityId = ActivityId.Of(command.Activity.Id);

            // Load only the activity itself (no children)
            var activity = await context.Activities
                .FindAsync([activityId], cancellationToken);

            if (activity is null)
                throw new ActivityNotFoundException(command.Activity.Id);

            await context.ActivityIncludes
                .Where(x => x.ActivityId == activityId)
                .ExecuteDeleteAsync(cancellationToken);

            await context.ActivityNecessities
                .Where(x => x.ActivityId == activityId)
                .ExecuteDeleteAsync(cancellationToken);

            activity.ClearIncludes();
            activity.ClearNecessities();

            // Add new Childs
            if (command.Activity.Includes != null && command.Activity.Includes.Any())
            {
                foreach (var include in command.Activity.Includes)
                {
                    activity.AddInclude(
                        include.Title,
                        include.Description,
                        activityId,
                        include.Id == Guid.Empty ? null : ActivityIncludeId.Of(include.Id),
                        include.IsItenerary
                    );
                }
            }

            if (command.Activity.Necessities != null && command.Activity.Necessities.Any())
            {
                foreach (var necessity in command.Activity.Necessities)
                {
                    activity.AddNecessity(
                        necessity.Title,
                        necessity.Description,
                        activityId,
                        necessity.Id == Guid.Empty ? null : ActivityNecessityId.Of(necessity.Id)
                    );
                }
            }

            var updatedActivity = command.Activity.Adapt<Domain.Models.Activity>();
            activity.Update(updatedActivity);

            await context.SaveChangesAsync(cancellationToken);

            return new UpdateActivityResult(true);
        }
    }
}
