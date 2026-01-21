using System.Security.Cryptography.X509Certificates;

namespace Transportation.API.Models
{
    public class Driver
    {
        public Guid Id { get; set; }
        public string FirstName { get; set; } = default!;
        public string LastName { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string ContactNumber { get; set; } = default!;
        public int? UserId { get; set; }
        public List<DriverSchedule> DriverSchedules { get; set; } = new();
    }
}
