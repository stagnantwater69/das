namespace WebApplication1.Models
{
    public class ActivityLogEntity
    {
        public int Id { get; set; }
        public string Description { get; set; }
        public string User { get; set; }
        public DateTime Timestamp { get; set; }
        public string Type { get; set; } // reservation, gatepass, locker
    }

}
