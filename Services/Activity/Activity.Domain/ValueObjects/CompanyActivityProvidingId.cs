
namespace Activity.Domain.ValueObjects
{
    public class CompanyActivityProvidingId
    {
        public Guid Value { get; }
        public CompanyActivityProvidingId(Guid value) => Value = value;
        public static CompanyActivityProvidingId Of(Guid value)
        {
            ArgumentNullException.ThrowIfNull(value);
            if (value == Guid.Empty)
            {
                throw new DomainException("CompanyActivityProvidingId cannot be empty.");
            }
            return new CompanyActivityProvidingId(value);
        }
    }
}
