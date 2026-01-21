
using Activity.Application.Services.LocationTypes.Commands.CreateLocationType;

namespace Activity.API.Endpoints.LocationType
{
    public record CreateLocationTypeRequest(LocationTypeDTO LocationType);
    public record CreateLocationTypeResponse(Guid Id);
    public class CreateLocationType : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapPost("/locationType", async(CreateLocationTypeRequest request, ISender sender) =>
            {
                var command = request.Adapt<CreateLocationTypeCommand>();
                var result = await sender.Send(command);
                var response = result.Adapt<CreateLocationTypeResponse>();
                return Results.Created($"/locationType/{response.Id}", response);
            })
             .WithName("CreateLocationType")
            .Produces<CreateLocationTypeResponse>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .WithSummary("Creates a new location type")
            .WithDescription("Creates a new location type with the provided details.");
            ;
        }
    }
}
