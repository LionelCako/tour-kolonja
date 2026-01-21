
namespace Activity.Domain.Models
{
    public class CompanyType : Entity<CompanyTypeId>
    {
        public string Title { get; private set; } = default!;
        public string Description { get; private set; } = default!;
        public static CompanyType Create(CompanyTypeId id, string title, string description)
        {
            ArgumentNullException.ThrowIfNull(title);
            ArgumentNullException.ThrowIfNull(description);
            var companyType = new CompanyType()
            {
                Id = id,
                Title = title,
                Description = description
            };
            return companyType;
        }

        public void SetId(CompanyTypeId id)
        {
            Id = id;
        }

    }
}
