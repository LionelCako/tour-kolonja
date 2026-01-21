namespace Activity.Application.Services.LocationTypes.Queries.GetAllLocationType
{
    public record GetAllLocationTypeQuery() : IQuery<GetAllLocationTypeResult>;
    public record GetAllLocationTypeResult(IEnumerable<LocationTypeDTO> Result);
}
