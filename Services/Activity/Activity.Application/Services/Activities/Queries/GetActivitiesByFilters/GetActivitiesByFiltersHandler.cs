using System.Linq.Dynamic.Core;

namespace Activity.Application.Services.Activities.Queries.GetActivitiesByFilters
{
    public class GetActivitiesByFiltersHandler(IApplicationDbContext context)
        : IQueryHandler<GetActivitiesByFiltersQuery, GetActivitiesByFiltersResult>
    {
        public async Task<GetActivitiesByFiltersResult> Handle(GetActivitiesByFiltersQuery query, CancellationToken cancellationToken)
        {
            var page = query.PaginationRequest.Page;
            var pageSize = query.PaginationRequest.PageSize;

            var filters = query.Filters;

            var baseQuery = context.Activities.Where(
                a => (filters.MinPrice == null || a.Price >= filters.MinPrice) &&
                     (filters.MaxPrice == null || a.Price <= filters.MaxPrice) &&
                     (filters.MinDuration == null || a.DurationInHours >= filters.MinDuration) &&
                     (filters.MaxDuration == null || a.DurationInHours <= filters.MaxDuration)
            );

            var totalActivities = await baseQuery.CountAsync(cancellationToken);

            // Dynamic sorting
            baseQuery = baseQuery.OrderBy($"{filters.OrderBy} {filters.SortDirection}");

            var activities = await baseQuery
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            var activitiesDTO = activities.ProjectActivitiesToListedDTO();
            foreach(var activityDTO in activitiesDTO)
            {
                activityDTO.GetAverageActivityRating(context);
            }

            var paginationResult = new PaginatedResult<ActivityListedDTO>(page, pageSize, totalActivities, activitiesDTO);
            return new GetActivitiesByFiltersResult(paginationResult);
        }
    }
}
