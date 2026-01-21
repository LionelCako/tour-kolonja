
namespace Activity.Infrastructure.Data.Configurations
{
    public class LocationConfiguration : IEntityTypeConfiguration<Location>
    {
        public void Configure(EntityTypeBuilder<Location> builder)
        {
            builder.HasKey(l => l.Id);
            builder.Property(l => l.Id).HasConversion(
                locationId => locationId.Value,
                dbId => LocationId.Of(dbId));

            builder.Property(l => l.LocationTypeId)
               .HasConversion(
                   id => id.Value,
                   dbId => LocationTypeId.Of(dbId));

            builder.HasOne(l => l.LocationType)
                   .WithMany()
                   .HasForeignKey(l => l.LocationTypeId)
                   .IsRequired();

            builder.Property(l => l.Address).HasMaxLength(100);

            builder.Property(l => l.Latitude).IsRequired().HasColumnType("decimal(10,8)");
            builder.Property(l => l.Longitude).IsRequired().HasColumnType("decimal(10,8)");
        }
    }
}
