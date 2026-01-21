
namespace Activity.Application.Mappings
{
    public static class MapsterConfig
    {
        public static void RegisterMappings()
        {
            // Global rules for ValueObject <-> Guid
            TypeAdapterConfig<Guid, ActivityId>.NewConfig()
                .MapWith(src => new ActivityId(src));
            TypeAdapterConfig<ActivityId, Guid>.NewConfig()
                .MapWith(src => src.Value);

            TypeAdapterConfig<Guid, CompanyId>.NewConfig()
                .MapWith(src => new CompanyId(src));
            TypeAdapterConfig<CompanyId, Guid>.NewConfig()
                .MapWith(src => src.Value);

            TypeAdapterConfig<Guid, LocationId>.NewConfig()
                .MapWith(src => new LocationId(src));
            TypeAdapterConfig<LocationId, Guid>.NewConfig()
                .MapWith(src => src.Value);

            TypeAdapterConfig<Guid, LocationTypeId>.NewConfig()
                .MapWith(src => new LocationTypeId(src));
            TypeAdapterConfig<LocationTypeId, Guid>.NewConfig()
                .MapWith(src => src.Value);

            TypeAdapterConfig<Guid, CompanyTypeId>.NewConfig()
                .MapWith(src => new CompanyTypeId(src));
            TypeAdapterConfig<CompanyTypeId, Guid>.NewConfig()
                .MapWith(src => src.Value);

            TypeAdapterConfig<Guid, CompanyActivityId>.NewConfig()
                .MapWith(src => new CompanyActivityId(src));
            TypeAdapterConfig<CompanyActivityId, Guid>.NewConfig()
                .MapWith(src => src.Value);

            TypeAdapterConfig<Guid, ActivityIncludeId>.NewConfig()
                .MapWith(src => new ActivityIncludeId(src));
            TypeAdapterConfig<ActivityIncludeId, Guid>.NewConfig()
                .MapWith(src => src.Value);

            TypeAdapterConfig<Guid, ActivityNecessityId>.NewConfig()
                .MapWith(src => new ActivityNecessityId(src));
            TypeAdapterConfig<ActivityNecessityId, Guid>.NewConfig()
                .MapWith(src => src.Value);

            TypeAdapterConfig<Guid, ActivityRatingId>.NewConfig()
                .MapWith(src => new ActivityRatingId(src));
            TypeAdapterConfig<ActivityRatingId, Guid>.NewConfig()
                .MapWith(src => src.Value);

            TypeAdapterConfig<Guid, CompanyActivityProvidingId>.NewConfig()
                .MapWith(src => new CompanyActivityProvidingId(src));
            TypeAdapterConfig<CompanyActivityProvidingId, Guid>.NewConfig()
                .MapWith(src => src.Value);

            TypeAdapterConfig<Guid, CompanyTypeRelId>.NewConfig()
                .MapWith(src => new CompanyTypeRelId(src));
            TypeAdapterConfig<CompanyTypeRelId, Guid>.NewConfig()
                .MapWith(src => src.Value);

        }
    }
}
