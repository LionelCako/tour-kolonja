
namespace Activity.Domain.ValueObjects
{
    public class CompanyTypeId
    {
        public Guid Value { get; }
        public CompanyTypeId(Guid value) => Value = value;
        public static CompanyTypeId Of(Guid value)
        {
            ArgumentNullException.ThrowIfNull(value);
            if (value == Guid.Empty)
            {
                throw new DomainException("CompanyTypeId cannot be empty.");
            }
            return new CompanyTypeId(value);
        }
    }
}
