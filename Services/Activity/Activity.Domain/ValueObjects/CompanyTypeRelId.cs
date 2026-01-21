
namespace Activity.Domain.ValueObjects
{
    public class CompanyTypeRelId
    {
        public Guid Value { get; }
        public CompanyTypeRelId(Guid value) => Value = value;
        public static CompanyTypeRelId Of(Guid value)
        {
            ArgumentNullException.ThrowIfNull(value);
            if (value == Guid.Empty)
            {
                throw new DomainException("CompanyTypeRelId cannot be empty.");
            }
            return new CompanyTypeRelId(value);
        }
    }
}
