
namespace Activity.Infrastructure.Data.Configurations
{
    public class LocationTypeConfiguration : IEntityTypeConfiguration<LocationType>
    {
        public void Configure(EntityTypeBuilder<LocationType> builder)
        {
            builder.HasKey(lt => lt.Id);
            builder.Property(lt => lt.Id).HasConversion(
                locationTypeId => locationTypeId.Value,
                dbId => LocationTypeId.Of(dbId));

            builder.Property(lt => lt.Title).IsRequired().HasMaxLength(50);
            builder.Property(lt => lt.Description).IsRequired().HasMaxLength(100);

            builder.Property(lt => lt.Color).HasDefaultValue("#007bff");
        }
    }
}
