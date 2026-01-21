
namespace Activity.Infrastructure.Data.Configurations
{
    public class CompanyConfiguration : IEntityTypeConfiguration<Company>
    {
        public void Configure(EntityTypeBuilder<Company> builder)
        {
            builder.HasKey(c => c.Id);
            builder.Property(c => c.Id).HasConversion(
                companyId => companyId.Value,
                dbId => CompanyId.Of(dbId));

            builder.Property(c => c.Name).IsRequired().HasMaxLength(100);
            builder.Property(c => c.Description).IsRequired().HasMaxLength(1000);

            builder.Property(c => c.Logo).IsRequired();

            builder.Property(c => c.ContactEmail).HasMaxLength(100);
            builder.Property(c => c.ContactPhone).HasMaxLength(20);

            builder.HasMany(c => c.CompanyTypes)
                .WithOne()
                .HasForeignKey(ctr => ctr.CompanyId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(c => c.CompanyActivities)
                .WithOne()
                .HasForeignKey(ca => ca.CompanyId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
