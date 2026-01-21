
namespace Transportation.API.Transportation.Driver.DeleteDriver
{
    //public record DeleteDriverRequest(int Id);
    public record DeleteDriverResponse(bool Success);
    public class DeleteDriverEndpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapDelete("/driver/{id}", async (Guid id, ISender sender) =>
            {
                var result = await sender.Send(new DeleteDriverCommand(id));
                var response = new DeleteDriverResponse(result.Success);
                return response;
            })
            .WithName("DeleteDriver")
            .Produces<DeleteDriverResponse>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .WithSummary("Delete Driver By Id")
            .WithDescription("Delete Driver by the given Id.");
        }
    }
}
