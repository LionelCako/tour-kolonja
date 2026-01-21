
namespace Transportation.API.Transportation.Driver.GetDriverById
{
    public record GetDriverByIdQuery(Guid Id) : IQuery<GetDriverByIdResult>;
    public record GetDriverByIdResult(Models.Driver driver);
    public class GetDriverByIdQueryHandler(IDriverRepository repository) : 
        IRequestHandler<GetDriverByIdQuery, GetDriverByIdResult>
    {
        public async Task<GetDriverByIdResult> Handle(GetDriverByIdQuery query, CancellationToken cancellationToken)
        {
            var driverToReturn = await repository.GetDriverByIdAsync(query.Id, cancellationToken);

            if (driverToReturn == null)
            {
                throw new DriverNotFoundException(query.Id);
            }

            var result = new GetDriverByIdResult(driverToReturn);

            return result;
        }
    }
}
