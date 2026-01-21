
namespace Activity.Domain.Models
{
    public class CompanyTypeRel : Entity<CompanyTypeRelId>
    {
        public CompanyId CompanyId { get; private set; } = default!;
        public CompanyTypeId CompanyTypeId { get; private set; } = default!;
        private CompanyTypeRel() { }
        internal CompanyTypeRel(CompanyId companyId, CompanyTypeId companyTypeId)
        {
            Id = CompanyTypeRelId.Of(Guid.NewGuid());
            CompanyId = companyId;
            CompanyTypeId = companyTypeId;
        }

        public void SetId(CompanyTypeRelId id)
        {
            Id = id;
        }

    }
}
