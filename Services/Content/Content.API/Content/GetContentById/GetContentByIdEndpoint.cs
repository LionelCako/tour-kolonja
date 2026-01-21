
using Content.API.Models;

namespace Content.API.Content.GetContentById
{
    //public record GetContentByIdRequest(int id)

    public record GetContentByIdResponse(ContentMain content);

    public class GetContentByIdEndpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapGet("/content/{id}", 
                async (int id, ISender sender) =>
            {
                var result = await sender.Send(new GetContentByIdQuery(id));

                var response = new GetContentByIdResponse(result.content);

                return response;
            }).WithName("GetContentById")
            .Produces<GetContentByIdResponse>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .WithSummary("Get the content by Id")
            .WithDescription("Get the content by the given Id.");
        }
    }
}
