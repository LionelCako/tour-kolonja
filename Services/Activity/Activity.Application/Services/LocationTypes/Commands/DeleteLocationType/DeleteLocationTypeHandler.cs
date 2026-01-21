
namespace Activity.Application.Services.LocationTypes.Commands.DeleteLocationType
{
    public class DeleteLocationTypeCommandHandler(IApplicationDbContext context)
        : ICommandHandler<DeleteLocationTypeCommand, DeleteLocationTypeResult>
    {
        public async Task<DeleteLocationTypeResult> Handle(DeleteLocationTypeCommand command, CancellationToken cancellationToken)
        {
            var locationTypeId = LocationTypeId.Of(command.Id);

            var locationType = await context.LocationTypes.FindAsync([locationTypeId], cancellationToken);
            if (locationType is null)
            {
                return new DeleteLocationTypeResult(false, "LocationType not Found");
            }
            context.LocationTypes.Remove(locationType);
            await context.SaveChangesAsync(cancellationToken);
            return new DeleteLocationTypeResult(true, "LocationType deleted Successfully");
        }
    }
}
