namespace Transportation.API.Transportation.Driver.GetDriverByCredentials
{
    public record GetDriverByCredentialsRequest(string FirstName, string LastName, string Email);
    public record GetDriverByCredentialsResponse(Models.Driver driver);
    public class GetDriverByCredentialsEndpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapGet("/driver/credentials/{firstName}/{lastName}/{email}", async (string firstName, string lastName, string email, ISender sender) =>
            {
                var result = await sender.Send(new GetDriverByCredentialsQuery(firstName, lastName, email));

                return new GetDriverByCredentialsResponse(result.driver);
            })
            .WithName("GetDriverByCredentials")
            .Produces<GetDriverByCredentialsResponse>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .WithSummary("Get Driver By Credentials")
            .WithDescription("Get Driver details by given credentials");
        }
    }
}
