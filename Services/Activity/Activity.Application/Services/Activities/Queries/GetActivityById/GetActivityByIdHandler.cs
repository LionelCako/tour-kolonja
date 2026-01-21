namespace Activity.Application.Services.Activities.Queries.GetActivityById
{
    public class GetActivityByIdHandler(IApplicationDbContext context)
        : IQueryHandler<GetActivitiesByIdQuery, GetActivitiesByIdResult>
    {
        public async Task<GetActivitiesByIdResult> Handle(GetActivitiesByIdQuery request, CancellationToken cancellationToken)
        {
            var activityId = ActivityId.Of(request.Id);

            var activity = await context.Activities
                .Where(a => a.Id == activityId)
                .FirstOrDefaultAsync();


            if(activity == null)
            {
                return new GetActivitiesByIdResult(new ActivityDTO());
            }

            activity.FetchActivityChildren(context);

            var activityDTO = activity.ProjectActivityToDTO();

            activityDTO.GetAverageActivityRating(context);

            return new GetActivitiesByIdResult(activityDTO);
        }
    }
}
