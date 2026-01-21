
using Activity.API.Services;
using Activity.Application.Services.Activities.Commands.UpdateActivity;
using System.Text.Json;

namespace Activity.API.Endpoints.Activity
{
    public record UpdateActivityRequest(ActivityDTO Activity);
    public record UpdateActivityResponse(bool IsSuccess);
    public class UpdateActivity : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapPut("/activity", async (UpdateActivityRequest request, ISender sender) =>
            {
                var command = request.Adapt<UpdateActivityCommand>();
                var result = await sender.Send(command);

                var response = result.Adapt<UpdateActivityResponse>();

                return Results.Ok(response);
            })
            .WithName("UpdateActivity")
            .Produces<UpdateActivityResponse>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .WithSummary("Updates a new activity")
            .WithDescription("Updates a new activity with the provided details.");
        }
    }
}
