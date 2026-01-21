
namespace Transportation.API.Transportation.Driver.GetDriverById
{
    //public record GetDriverByIdRequest(int id)

    public record GetDriverByIdResponse(Models.Driver driver);
    public class GetDriverByIdEndpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapGet("/driver/{id}", async (Guid id, ISender sender) =>
            {
                var result = await sender.Send(new GetDriverByIdQuery(id));

                return new GetDriverByIdResponse(result.driver);
            })
            .WithName("GetDriverById")
            .Produces<GetDriverByIdResponse>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .WithSummary("Get Driver By Id")
            .WithDescription("Get Driver details by given Id");
        }
    }
}
