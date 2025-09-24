namespace WebApplication1.Models.ViewModels
{
    public class AdminDashboardViewModel
    {
        public int PendingReservations { get; set; }
        public int TotalSubmittedReservations { get; set; }

        public int GatePassRequests { get; set; }
        public int GatePassPending { get; set; }
        public int GatePassToday { get; set; }

        public int LockerRequests { get; set; }
        public int LockerPending { get; set; }
        public int LockerAvailable { get; set; }

        public List<ActivityLog> RecentActivities { get; set; } = new();
    }


    public class ActivityLog
    {
        public string Title { get; set; } = "";
        public string User { get; set; } = "";
        public string TimeAgo { get; set; } = "";
        public string Type { get; set; } = ""; // reservation, gatepass, locker
    }
}
