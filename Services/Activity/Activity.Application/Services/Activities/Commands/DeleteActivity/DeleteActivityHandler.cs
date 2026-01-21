namespace Activity.Application.Services.Activities.Commands.DeleteActivity
{
    public class DeleteActivityCommandHandler(IApplicationDbContext context)
        : ICommandHandler<DeleteActivityCommand, DeleteActivityResult>
    {
        public async Task<DeleteActivityResult> Handle(DeleteActivityCommand command, CancellationToken cancellationToken)
        {
            var activityId = ActivityId.Of(command.Id);

            var activity = await context.Activities
                .FindAsync([activityId], cancellationToken);

            if (activity is null)
                throw new ActivityNotFoundException(command.Id);

            context.Activities.Remove(activity);
            await context.SaveChangesAsync(cancellationToken);

            return new DeleteActivityResult(true);
        }
    }
}
