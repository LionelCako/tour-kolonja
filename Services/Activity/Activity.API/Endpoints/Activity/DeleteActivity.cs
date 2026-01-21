
using Activity.Application.Services.Activities.Commands.DeleteActivity;

namespace Activity.API.Endpoints.Activity
{
    //public record DeleteActivityRequest(Guid Id);
    public record DeleteActivityResponse(bool IsSuccess);

    public class DeleteActivity : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapDelete("/activity/{id}", async (Guid id, ISender sender) =>
            {
                var command = new DeleteActivityCommand(id);

                var result = await sender.Send(command);

                var response = result.Adapt<DeleteActivityResponse>();

                return Results.Ok(response);
            })
            .WithName("DeleteActivity")
            .Produces<DeleteActivityResponse>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .WithSummary("Deletes a new activity")
            .WithDescription("Deletes a new activity with the provided details."); ;
        }
    }
}
