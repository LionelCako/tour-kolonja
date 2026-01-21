
using Activity.Application.Services.LocationTypes.Commands.UpdateLocationType;

namespace Activity.API.Endpoints.LocationType
{
    public record UpdateLocationTypeRequest(LocationTypeDTO LocationType);
    public record UpdateLocationTypeResponse(bool IsSuccess, string ErrorMessage);
    public class UpdateLocationType : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapPut("/locationType", async (UpdateLocationTypeRequest request, ISender sender) =>
            {
                var command = request.Adapt<UpdateLocationTypeCommand>();
                var result = await sender.Send(command);
                var response = result.Adapt<UpdateLocationTypeResponse>();
                if (response.IsSuccess)
                {
                    return Results.Ok(response);
                }
                else
                {
                    return Results.BadRequest(response);
                }
            })
             .WithName("UpdateLocationType")
            .Produces<UpdateLocationTypeResponse>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .WithSummary("Updates an existing location type")
            .WithDescription("Updates an existing location type with the provided details.");
            ;
        }
    }
}
