
namespace Activity.Domain.Models
{
    public class LocationType : Entity<LocationTypeId>
    {
        public string Title { get; private set; } = default!;
        public string Description { get; private set; } = default!;
        public string? Color { get; private set; }

        private LocationType() { }
        public static LocationType Create(LocationTypeId id, string title, string description, string? color = null)
        {
            ArgumentNullException.ThrowIfNull(title);
            ArgumentNullException.ThrowIfNull(description);

            return new LocationType
            {
                Id = id,
                Title = title,
                Description = description,
                Color = color ?? "#007bff"
            };
        }

        public LocationType Update(string title, string description, string? color)
        {
            if (!string.IsNullOrWhiteSpace(title))
                Title = title;

            if (!string.IsNullOrWhiteSpace(description))
                Description = description;

            if (!string.IsNullOrWhiteSpace(color))
                Color = color;

            return this;
        }


        public void SetId(LocationTypeId id)
        {
            Id = id;
        }

    }
}
