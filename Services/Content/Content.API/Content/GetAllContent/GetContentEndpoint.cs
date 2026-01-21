using Content.API.Models;

namespace Content.API.Content.GetAllContent
{
    public record GetContentResponse(IReadOnlyList<ContentMain> Content);
    public class GetContentEndpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapGet("/content",
                async(ISender sender) =>
                {
                    var result = await sender.Send(new GetAllContentQuery());

                    var response = result.Adapt<GetContentResponse>();

                    return response;
                }).WithName("GetContent")
            .Produces<GetContentResponse>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .WithSummary("Get the content")
            .WithDescription("Get the content");
        }
    }
}
