namespace Activity.Application.Services.Activities.Commands.CreateActivity
{
    public class CreateActivityCommandHandler(IApplicationDbContext context)
        : ICommandHandler<CreateActivityCommand, CreateActivityResult>
    {
        public async Task<CreateActivityResult> Handle(CreateActivityCommand command, CancellationToken cancellationToken)
        {
            var activity = CreateNewActivity(command.Activity);

            context.Activities.Add(activity);
            await context.SaveChangesAsync(cancellationToken);

            return new CreateActivityResult(activity.Id.Value);
        }

        private Domain.Models.Activity CreateNewActivity(ActivityDTO activityDTO)
        {
            var activity = Domain.Models.Activity.Create(
                ActivityId.Of(Guid.NewGuid()),
                activityDTO.Title,
                activityDTO.Description,
                activityDTO.LocationId.HasValue && activityDTO.LocationId.Value != Guid.Empty ? LocationId.Of(activityDTO.LocationId.Value) : null,
                activityDTO.Price,
                activityDTO.DurationInHours);

            if (activityDTO.Includes != null && activityDTO.Includes.Any())
            {
                foreach (var include in activityDTO.Includes)
                {
                    activity.AddInclude(include.Title, include.Description, activity.Id, null, include.IsItenerary);
                }
            }
            if (activityDTO.Necessities != null && activityDTO.Necessities.Any())
            {
                foreach (var necessity in activityDTO.Necessities)
                {
                    activity.AddNecessity(necessity.Title, necessity.Description, activity.Id, null);
                }
            }
            return activity;
        }
    }
}
