
namespace Activity.Application.Services.LocationTypes.Commands.UpdateLocationType
{
    public record UpdateLocationTypeCommand(LocationTypeDTO LocationType) : ICommand<UpdateLocationTypeResult>;
    public record UpdateLocationTypeResult(bool IsSuccess, string ErrorMessage);    
}
