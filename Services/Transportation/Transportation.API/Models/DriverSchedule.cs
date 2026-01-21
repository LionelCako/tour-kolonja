namespace Transportation.API.Models
{
    public class DriverSchedule
    {
        public DateTime DepartureTime { get; set; }
        public DateTime ArrivalTime { get; set; }
        public DayOfWeek DayOfWeek { get; set; }
        public string StartLocation { get; set; } = default!;
        public string EndLocation { get; set; } = default!;
    }
}
