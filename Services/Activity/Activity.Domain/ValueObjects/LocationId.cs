
namespace Activity.Domain.ValueObjects
{
    public class LocationId
    {
        public Guid Value { get; }
        public LocationId(Guid value) => Value = value;
        public static LocationId Of(Guid value)
        {
            ArgumentNullException.ThrowIfNull(value);
            if (value == Guid.Empty)
            {
                throw new DomainException("LocationId cannot be empty.");
            }
            return new LocationId(value);
        }
    }
}
