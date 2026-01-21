namespace Transportation.API.Transportation.Driver.GetDefaultSchedules
{
    // Query and Result DTOs
    public record GetDefaultSchedulesQuery(string FirstName, string LastName) : IQuery<GetDefaultSchedulesResult>;

    public record GetDefaultSchedulesResult(Guid TransportationId, IEnumerable<DriverSchedule> Schedules);

    // Handler
    public class GetDefaultSchedulesHandler : IRequestHandler<GetDefaultSchedulesQuery, GetDefaultSchedulesResult>
    {
        private readonly IDriverRepository _repository;

        public GetDefaultSchedulesHandler(IDriverRepository repository)
        {
            _repository = repository;
        }

        public async Task<GetDefaultSchedulesResult> Handle(GetDefaultSchedulesQuery request, CancellationToken cancellationToken)
        {
            // Fetch schedules from repository
            var driver = await _repository.GetDriverScheduleForDefaultDriver(request.FirstName, request.LastName, cancellationToken);

            if (driver == null || !driver.DriverSchedules.Any())
            {
                throw new Models.Exceptions.DriverNotFoundException(request.FirstName, request.LastName, "");
            }

            return new GetDefaultSchedulesResult(driver.Id, driver.DriverSchedules);
        }
    }

}
