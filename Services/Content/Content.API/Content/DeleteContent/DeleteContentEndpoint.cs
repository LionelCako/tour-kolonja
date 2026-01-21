namespace Content.API.Content.DeleteContent
{
    //public record DeleteContentRequest();
    public record DeleteContentResponse(bool Success);
    public class DeleteContentEndpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapDelete("/content/{id}", async (int id, ISender sender) =>
            {
                var result = await sender.Send(new DeleteContentCommand(id));

                var response = result.Adapt<DeleteContentResponse>(); // Conversion from command result to response

                if (response.Success)
                {
                    return Results.Ok(new DeleteContentResponse(true));
                }
                else
                {
                    return Results.NotFound("Content not found or deletion failed.");
                }
            })
                .WithName("DeleteContent")
                .Produces<DeleteContentResponse>(StatusCodes.Status200OK)
                .ProducesProblem(StatusCodes.Status404NotFound)
                .WithSummary("Delete Content By Id")
                .WithDescription("Delete Content By Id.");
        }
    }
}
