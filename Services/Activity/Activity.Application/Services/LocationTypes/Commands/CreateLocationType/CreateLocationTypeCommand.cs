namespace Activity.Application.Services.LocationTypes.Commands.CreateLocationType
{
    public record CreateLocationTypeCommand(LocationTypeDTO LocationType)
        : ICommand<CreateLocationTypeResult>;

    public record CreateLocationTypeResult(Guid Id);

}
