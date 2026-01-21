
namespace Transportation.API.Transportation.Driver.StoreDriver
{
    public record StoreDriverScheduleRequest
    {
        public Guid Id { get; set; }
        public DateTime DepartureTime { get; set; }
        public DateTime ArrivalTime { get; set; }
        public DayOfWeek DayOfWeek { get; set; }
        public string StartLocation { get; set; } = default!;
        public string EndLocation { get; set; } = default!;
    }
    public record StoreDriverRequest (
        Guid Id,
        string FirstName,
        string LastName,
        string Email,
        string ContactNumber,
        int? UserId,
        List<StoreDriverScheduleRequest> DriverSchedules
    );

    public record StoreDriverResponse (
        Guid Id
    );

    public class StoreDriverEndpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapPost("/driver", async(StoreDriverRequest request, ISender sender) =>
            {
                var command = request.Adapt<StoreDriverCommand>();

                var result = await sender.Send(command);

                var response = result.Adapt<StoreDriverResponse>();

                return Results.Created($"/driver/{response.Id}", response);
            })
            .WithName("StoreDriver")
            .Produces<StoreDriverResponse>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .WithSummary("Store the driver")
            .WithDescription("Store the driver with the provided details.");
        }
    }
}
