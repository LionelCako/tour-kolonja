
using Activity.Application.FilterHelpers;
using Activity.Application.Services.Activities.Queries.GetActivitiesByFilters;
using BuildingBlocks.Pagination;

namespace Activity.API.Endpoints.Activity
{
    public record GetActivityByFiltersResponse(PaginatedResult<ActivityListedDTO> Result);
    public class GetActivitiesByFilters : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapGet("/activities", async ([AsParameters] PaginationRequest paginationRequest, [AsParameters] ActivityFilter filters, ISender sender) =>
            {
                var query = new GetActivitiesByFiltersQuery(paginationRequest, filters);

                var result = await sender.Send(query);
                var response = result.Adapt<GetActivityByFiltersResponse>();

                return Results.Ok(response);
            })
            .WithName("GetActivities")
            .Produces<GetActivityByFiltersResponse>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .WithSummary("Get paginated activities")
            .WithDescription("Get activities by given params");
        }
    }
}
