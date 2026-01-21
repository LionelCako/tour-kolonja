
namespace Activity.Domain.ValueObjects
{
    public class ActivityNecessityId
    {
        public Guid Value { get; }
        public ActivityNecessityId(Guid value) => Value = value;
        public static ActivityNecessityId Of(Guid value)
        {
            ArgumentNullException.ThrowIfNull(value);
            if (value == Guid.Empty)
            {
                throw new DomainException("ActivityNecessityId cannot be empty.");
            }
            return new ActivityNecessityId(value);
        }
    }
}
