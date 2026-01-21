
namespace Activity.Domain.Models
{
    public class Location : Entity<LocationId>
    {
        public string? Address { get; private set; }
        public decimal Latitude { get; private set; }
        public decimal Longitude { get; private set; }
        public LocationType LocationType { get; private set; } = default!;
        public LocationTypeId LocationTypeId { get; private set; } = default!;

        public static Location Create(LocationId id, string address, decimal latitude, decimal longitude, LocationTypeId locationTypeId)
        {
            ArgumentNullException.ThrowIfNull(latitude);
            ArgumentNullException.ThrowIfNull(longitude);
            ArgumentNullException.ThrowIfNull(locationTypeId);

            if (latitude < -90 || latitude > 90)
                throw new ArgumentOutOfRangeException(nameof(latitude), "Latitude must be between -90 and 90.");

            if (longitude < -180 || longitude > 180)
                throw new ArgumentOutOfRangeException(nameof(longitude), "Longitude must be between -180 and 180.");

            var location = new Location()
            {
                Id = id,
                Address = address,
                Latitude = latitude,
                Longitude = longitude,
                LocationTypeId = locationTypeId
            };
            return location;
        }

        public void SetId(LocationId id)
        {
            Id = id;
        }

    }
}
