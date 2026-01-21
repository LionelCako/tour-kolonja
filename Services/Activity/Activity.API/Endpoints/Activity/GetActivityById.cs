
using Activity.Application.Services.Activities.Queries.GetActivityById;

namespace Activity.API.Endpoints.Activity
{
    public record GetActivityByIdResponse(ActivityDTO Activity);
    public class GetActivityById : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapGet("/activities/{id:guid}", async (Guid id, ISender sender) =>
            {
                var query = new GetActivitiesByIdQuery(id);
                var result = await sender.Send(query);
                if (result.Activity == null)
                {
                    return Results.NotFound();
                }
                var response = result.Adapt<GetActivityByIdResponse>();
                return Results.Ok(response);
            });
        }
    }
}
