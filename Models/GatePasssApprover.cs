using System;

namespace WebApplication1.Models
{
    public class GatePassApprover
    {
        public int Id { get; set; }
        public string Name { get; set; } // Approver's name
        public string Decision { get; set; } = "Pending"; // "Approved", "Rejected", "Pending"
        public DateTime? DecisionDate { get; set; }

        // Foreign key
        public int GatePassId { get; set; }
        public GatePass GatePass { get; set; }
    }
}
