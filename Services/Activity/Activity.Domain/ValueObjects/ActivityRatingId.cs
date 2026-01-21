
namespace Activity.Domain.ValueObjects
{
    public class ActivityRatingId
    {
        public Guid Value { get; }
        public ActivityRatingId(Guid value) => Value = value;
        public static ActivityRatingId Of(Guid value)
        {
            ArgumentNullException.ThrowIfNull(value);
            if (value == Guid.Empty)
            {
                throw new DomainException("ActivityRatingId cannot be empty.");
            }
            return new ActivityRatingId(value);
        }
    }
}
