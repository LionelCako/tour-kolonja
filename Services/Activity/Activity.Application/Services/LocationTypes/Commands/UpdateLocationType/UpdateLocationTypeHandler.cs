

namespace Activity.Application.Services.LocationTypes.Commands.UpdateLocationType
{
    public class UpdateLocationTypeCommandHandler(IApplicationDbContext context)
        : ICommandHandler<UpdateLocationTypeCommand, UpdateLocationTypeResult>
    {
        public async Task<UpdateLocationTypeResult> Handle(UpdateLocationTypeCommand command, CancellationToken cancellationToken)
        {
            var locationTypeId = LocationTypeId.Of(command.LocationType.Id);

            var locationType = await context.LocationTypes.FindAsync([locationTypeId], cancellationToken);
            if (locationType is null)
            {
                return new UpdateLocationTypeResult(false, "LocationType not Found");
            }
            
            locationType.Update(
                command.LocationType.Title ?? locationType.Title,
                command.LocationType.Description ?? locationType.Description,
                command.LocationType.Color
            );

            context.LocationTypes.Update(locationType);

            await context.SaveChangesAsync(cancellationToken);

            return new UpdateLocationTypeResult(true, "LocationType updated Successfully");
        }

    }
}
