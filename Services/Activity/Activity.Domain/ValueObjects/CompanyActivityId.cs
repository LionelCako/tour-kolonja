
namespace Activity.Domain.ValueObjects
{
    public class CompanyActivityId
    {
        public Guid Value { get; }
        public CompanyActivityId(Guid value) => Value = value;
        public static CompanyActivityId Of(Guid value)
        {
            ArgumentNullException.ThrowIfNull(value);
            if (value == Guid.Empty)
            {
                throw new DomainException("CompanyActivityId cannot be empty.");
            }
            return new CompanyActivityId(value);
        }
    }
}
