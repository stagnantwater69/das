namespace WebApplication1.Models
{
    public class Reservation
    {
        public int Id { get; set; }
        public string UserId { get; set; } // who submitted
        public string OrganizationName { get; set; }
        public string ActivityTitle { get; set; }
        public string Speaker { get; set; }
        public string Venue { get; set; }
        public string Participants { get; set; }
        public string NatureOfActivity { get; set; }
        public DateTime DateNeeded { get; set; }
        public TimeSpan TimeFrom { get; set; }
        public TimeSpan TimeTo { get; set; }
        public string Purpose { get; set; }
        public string EquipmentNeeded { get; set; }
        public string SourceOfFunds { get; set; }

        // Approval info
        public bool AdminApproved { get; set; } = false;
        public DateTime? ApprovalDate { get; set; }
        public string ApprovedBy { get; set; } = "Pending";
        public string Status { get; set; } = "Pending";

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public List<ReservationApprover> Approvers { get; set; } = new();


    }

}
