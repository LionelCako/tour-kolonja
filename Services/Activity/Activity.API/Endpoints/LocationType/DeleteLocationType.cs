using Activity.Application.Services.LocationTypes.Commands.DeleteLocationType;

namespace Activity.API.Endpoints.LocationType
{
    public record DeleteLocationTypeResponse(bool IsSuccess, string ErrorMessage);
    public class DeleteLocationType : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapDelete("/locationType/{id:guid}", async (Guid id, ISender sender) =>
            {
                var command = new DeleteLocationTypeCommand(id);
                var result = await sender.Send(command);
                var response = new DeleteLocationTypeResponse(result.IsSuccess, result.ErrorMessage);
                return Results.Ok(response);
            })
            .WithName("DeleteLocationType")
            .Produces<DeleteLocationTypeResponse>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .WithSummary("Deletes a location type")
            .WithDescription("Deletes the location type with the specified ID.");
        }
    }
}
