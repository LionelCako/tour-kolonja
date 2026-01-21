using Activity.Application.FilterHelpers;

namespace Activity.Application.Services.Activities.Queries.GetActivitiesByFilters
{
    public record GetActivitiesByFiltersQuery(PaginationRequest PaginationRequest, ActivityFilter Filters) : IQuery<GetActivitiesByFiltersResult>;
    public record GetActivitiesByFiltersResult(PaginatedResult<ActivityListedDTO> Result);
}
