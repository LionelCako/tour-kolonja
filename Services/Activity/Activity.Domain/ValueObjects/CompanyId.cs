
namespace Activity.Domain.ValueObjects
{
    public class CompanyId
    {
        public Guid Value { get; }
        public CompanyId(Guid value) => Value = value;
        public static CompanyId Of(Guid value)
        {
            ArgumentNullException.ThrowIfNull(value);
            if (value == Guid.Empty)
            {
                throw new DomainException("CompanyId cannot be empty.");
            }
            return new CompanyId(value);
        }
    }
}
