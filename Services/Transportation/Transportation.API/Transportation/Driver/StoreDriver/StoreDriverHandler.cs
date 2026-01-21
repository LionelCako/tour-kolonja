
namespace Transportation.API.Transportation.Driver.StoreDriver
{
    public record StoreDriverScheduleCommand
    {
        public Guid Id { get; set; }
        public DateTime DepartureTime { get; set; }
        public DateTime ArrivalTime { get; set; }
        public DayOfWeek DayOfWeek { get; set; }
        public string StartLocation { get; set; } = default!;
        public string EndLocation { get; set; } = default!;
    }
    public record StoreDriverCommand(
        Guid Id,
        string FirstName,
        string LastName,
        string Email,
        string ContactNumber,
        int? UserId,
        List<StoreDriverScheduleCommand> DriverSchedules
    ) : ICommand<StoreDriverResult>;

    public record StoreDriverResult(
        Guid Id
    );

    public class StoreDriverCommandValidator : AbstractValidator<StoreDriverCommand>
    {
        public StoreDriverCommandValidator()
        {
            //Validation Rules here
        }
    }

    internal class StoreDriverCommandHandler(IDriverRepository repository)
        : ICommandHandler<StoreDriverCommand, StoreDriverResult>
    {
        public async Task<StoreDriverResult> Handle(StoreDriverCommand command, CancellationToken cancellationToken)
        {
            var driver = command.Adapt<Models.Driver>();

            if (command.Id == Guid.Empty)
            {
                var existingDriver = await repository.GetDriverByCredentialsAsync(command.FirstName, command.LastName, command.Email, cancellationToken);

                if (existingDriver != null)
                    driver.Id = existingDriver.Id;
            }
            else
            {
                var existingDriver = await repository.GetDriverByIdAsync(driver.Id, cancellationToken);
                
                if (existingDriver != null)
                {
                    driver.FirstName = existingDriver.FirstName;
                    driver.LastName = existingDriver.LastName;
                    driver.Email = existingDriver.Email;
                    driver.ContactNumber = existingDriver.ContactNumber;
                    driver.UserId = existingDriver.UserId;
                }
            }

            await repository.StoreDriverAsync(driver, cancellationToken);

            return new StoreDriverResult(driver.Id);
        }
    }
}
