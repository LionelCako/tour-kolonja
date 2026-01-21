
using MediatR;

namespace Transportation.API.Data
{
    public class DriverRepository(IDocumentSession session)
        : IDriverRepository
    {
        public async Task<bool> DeleteDriverAsync(Guid driverId, CancellationToken cancellationToken = default)
        {
            session.Delete<Driver>(driverId);
            await session.SaveChangesAsync(cancellationToken);
            return true;
        }

        public async Task<Driver?> GetDriverByCredentialsAsync(string firstName, string lastName, string email, CancellationToken cancellationToken = default)
        {
            var driver = await session.Query<Models.Driver>().Where(d =>
                d.FirstName == firstName &&
                d.LastName == lastName &&
                d.Email == email).FirstOrDefaultAsync();

            return driver;
        }

        public async Task<Driver> GetDriverScheduleForDefaultDriver(string firstName, string lastName, CancellationToken cancellationToken = default)
        {
            var driver = await session.Query<Models.Driver>().Where(d =>
                d.FirstName == firstName &&
                d.LastName == lastName).FirstOrDefaultAsync();

            return driver ?? new Driver();
        }

        public async Task<Driver?> GetDriverByIdAsync(Guid driverId, CancellationToken cancellationToken = default)
        {
            var driver = await session.LoadAsync<Models.Driver>(driverId, cancellationToken);

            return driver;
        }

        public async Task<Driver> StoreDriverAsync(Driver driver, CancellationToken cancellationToken = default)
        {
            session.Store(driver);
            await session.SaveChangesAsync(cancellationToken);
            return driver;
        }
    }
}
