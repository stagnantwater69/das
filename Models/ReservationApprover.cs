namespace WebApplication1.Models
{
    public class ReservationApprover
    {
        public int Id { get; set; }
        public string Name { get; set; } // Approver's name
        public string Decision { get; set; } // "Approved", "Rejected", or "Pending"
        public DateTime? DecisionDate { get; set; }
        public int ReservationId { get; set; }
        public Reservation Reservation { get; set; }
    }

}
