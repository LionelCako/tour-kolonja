using Activity.Domain.Models;
using System.Threading.Tasks;

namespace Activity.Application.Services.LocationTypes.Commands.CreateLocationType
{
    public class CreateLocationTypeCommandHandler(IApplicationDbContext context)
        : ICommandHandler<CreateLocationTypeCommand, CreateLocationTypeResult>
    {
        public async Task<CreateLocationTypeResult> Handle(CreateLocationTypeCommand command, CancellationToken cancellationToken)
        {
            var locationTypeCreated = await CreateLocationTypeAsync(command.LocationType, cancellationToken);

            return new CreateLocationTypeResult(locationTypeCreated.Id.Value);
        }

        private async Task<LocationType> CreateLocationTypeAsync(LocationTypeDTO locationTypeDTO, CancellationToken cancellationToken)
        {
            var locationType = LocationType.Create(
                LocationTypeId.Of(Guid.NewGuid()),
                locationTypeDTO.Title,
                locationTypeDTO.Description,
                locationTypeDTO.Color
            );

            await context.LocationTypes.AddAsync(locationType, cancellationToken);

            await context.SaveChangesAsync(cancellationToken);

            return locationType;
        }
    }
}
