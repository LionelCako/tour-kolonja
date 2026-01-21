
namespace Activity.Domain.ValueObjects
{
    public class ActivityIncludeId
    {
        public Guid Value { get; }
        public ActivityIncludeId(Guid value) => Value = value;
        public static ActivityIncludeId Of(Guid value)
        {
            ArgumentNullException.ThrowIfNull(value);
            if (value == Guid.Empty)
            {
                throw new DomainException("ActivityIncludeId cannot be empty.");
            }
            return new ActivityIncludeId(value);
        }
    }
}
