using Activity.API.Services;
using Activity.Application.Services.Activities.Commands.CreateActivity;
using System.Text.Json;

namespace Activity.API.Endpoints.Activity
{
    public record CreateActivityRequest(ActivityDTO Activity);
    public record CreateActivityResponse(Guid Id);

    public class CreateActivity : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapPost("/activities", async (HttpRequest req, IPhotoService photoService, ISender sender) =>
            {
                var form = await req.ReadFormAsync();
                var json = form["json"];
                if (string.IsNullOrWhiteSpace(json))
                {
                    throw new Exception("The format of the request is incorrect");
                }
                var request = JsonSerializer.Deserialize<CreateActivityRequest>(json!, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                    NumberHandling = System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString
                });

                // Map files manually
                var activityPhotoUrl = form.Files["activityPhotoUrl"];
                if (activityPhotoUrl != null && activityPhotoUrl.Length > 0)
                {
                    var uploadResult = await photoService.UploadPhotoAsync(activityPhotoUrl);
                    if (uploadResult.Error != null)
                    {
                        throw new Exception(uploadResult.Error.Message);
                    }
                    
                    request!.Activity.ActivityPhotoUrl = uploadResult.SecureUrl.AbsoluteUri;
                    request!.Activity.ActivityPhotoPublicId = uploadResult.PublicId;
                }

                var command = req.Adapt<CreateActivityCommand>();
                var result = await sender.Send(command);

                var response = result.Adapt<CreateActivityResponse>();

                return Results.Created($"/activities/{response.Id}", response);
            })
            .WithName("CreateActivity")
            .Produces<CreateActivityResponse>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .WithSummary("Creates a new activity")
            .WithDescription("Creates a new activity with the provided details.");
        }
    }
}
