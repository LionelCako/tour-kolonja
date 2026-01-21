namespace Activity.Application.Services.LocationTypes.Queries.GetAllLocationType
{
    public class GetAllLocationTypeHandler(IApplicationDbContext context)
        : IQueryHandler<GetAllLocationTypeQuery, GetAllLocationTypeResult>
    {
        public async Task<GetAllLocationTypeResult> Handle(GetAllLocationTypeQuery query, CancellationToken cancellationToken)
        {
            var locationTypes = await context.LocationTypes
                .AsNoTracking()
                .Select(lt => new LocationTypeDTO(lt.Id.Value, lt.Title, lt.Description, lt.Color)).ToListAsync(cancellationToken);

            return new GetAllLocationTypeResult(locationTypes);
        }
    }
}
