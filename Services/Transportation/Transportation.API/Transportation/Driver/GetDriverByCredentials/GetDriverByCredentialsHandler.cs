
using Transportation.API.Models;

namespace Transportation.API.Transportation.Driver.GetDriverByCredentials
{
    public record GetDriverByCredentialsQuery(string FirstName, string LastName, string Email) : IQuery<GetDriverByCredentialsResult>;
    public record GetDriverByCredentialsResult(Models.Driver driver);
    public class GetDriverByCredentialsQueryHandler(IDriverRepository repository) :
        IRequestHandler<GetDriverByCredentialsQuery, GetDriverByCredentialsResult>
    {
        public async Task<GetDriverByCredentialsResult> Handle(GetDriverByCredentialsQuery request, CancellationToken cancellationToken)
        {
            var driverToReturn = await repository.GetDriverByCredentialsAsync(request.FirstName, request.LastName, request.Email, cancellationToken);

            if (driverToReturn == null)
            {
                throw new Models.Exceptions.DriverNotFoundException(request.FirstName, request.LastName, request.Email);
            }

            return new GetDriverByCredentialsResult(driverToReturn);
        }
    }
}
