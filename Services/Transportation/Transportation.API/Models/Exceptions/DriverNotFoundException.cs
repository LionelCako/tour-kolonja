using BuildingBlocks.Exceptions;

namespace Transportation.API.Models.Exceptions
{
    public class DriverNotFoundException : NotFoundException
    {
        public DriverNotFoundException(Guid driverId) 
            : base($"Driver with id {driverId} was not found.")
        {
        }

        public DriverNotFoundException(string FirstName, string LastName, string Email)
            : base($"Driver {FirstName} {LastName} with email {Email} was not found.")
        {
        }
    }
}
