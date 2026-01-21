namespace Activity.Application.Services.Activities.Queries.GetActivityById
{
    public record GetActivitiesByIdQuery(Guid Id) : IQuery<GetActivitiesByIdResult>;
    public record GetActivitiesByIdResult(ActivityDTO Activity);
}
