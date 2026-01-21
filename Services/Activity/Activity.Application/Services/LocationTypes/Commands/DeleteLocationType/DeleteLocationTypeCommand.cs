
namespace Activity.Application.Services.LocationTypes.Commands.DeleteLocationType
{
    public record DeleteLocationTypeCommand(Guid Id) : ICommand<DeleteLocationTypeResult>;

    public record DeleteLocationTypeResult(bool IsSuccess, string ErrorMessage);
}
