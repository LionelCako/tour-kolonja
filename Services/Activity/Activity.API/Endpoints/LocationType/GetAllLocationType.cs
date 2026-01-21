
using Activity.Application.Services.LocationTypes.Queries.GetAllLocationType;

namespace Activity.API.Endpoints.LocationType
{
    public record GetAllLocationTypeResponse(IEnumerable<LocationTypeDTO> LocationTypes);
    public class GetAllLocationType : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapGet("/locationType", async (ISender sender) =>
            {
                var locationTypes = await sender.Send(new GetAllLocationTypeQuery());
                return Results.Ok(new GetAllLocationTypeResponse(locationTypes.Result));
            })
            .WithName("GetAllLocationTypes")
            .Produces<GetAllLocationTypeResponse>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .WithSummary("Get all Location Types")
            .WithDescription("Get all Location Types.");
        }
    }
}
