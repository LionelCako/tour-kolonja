namespace Transportation.API.Data
{
    public interface IDriverRepository
    {
        Task<Models.Driver?> GetDriverByIdAsync(Guid driverId, CancellationToken cancellationToken = default!);
        Task<Models.Driver> StoreDriverAsync(Models.Driver driver, CancellationToken cancellationToken = default!);
        Task<bool> DeleteDriverAsync(Guid driverId, CancellationToken cancellationToken = default!);
        Task<Models.Driver?> GetDriverByCredentialsAsync(string firstName, string lastName, string email, CancellationToken cancellationToken = default!);
        Task<Models.Driver> GetDriverScheduleForDefaultDriver(string firstName, string lastName, CancellationToken cancellationToken = default!);
    }
}
