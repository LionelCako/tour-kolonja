namespace Transportation.API.Transportation.Driver.GetDefaultSchedules
{
    public record GetDefaultSchedulesRequest(string FirstName, string LastName);
    public record GetDefaultSchedulesResponse(Guid TransportationId, IEnumerable<DriverSchedule> Schedules);

    // Endpoint class
    public class GetDefaultSchedulesEndpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapGet("/driver/default-schedules/{firstName}/{lastName}",
                async (string firstName, string lastName, ISender sender) =>
                {
                    // Create request DTO
                    var request = new GetDefaultSchedulesRequest(firstName, lastName);

                    // Convert request to query using Mapster
                    var query = request.Adapt<GetDefaultSchedulesQuery>();

                    // Send query via MediatR
                    var result = await sender.Send(query);

                    // Wrap result in response DTO
                    return new GetDefaultSchedulesResponse(result.TransportationId, result.Schedules);
                })
                .WithName("GetDefaultSchedules")
                .Produces<GetDefaultSchedulesResponse>(StatusCodes.Status200OK)
                .ProducesProblem(StatusCodes.Status400BadRequest)
                .WithSummary("Get Default Driver Schedules")
                .WithDescription("Returns the default schedules for a driver by first and last name.");
        }
    }
}
