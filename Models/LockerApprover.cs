using System;

namespace WebApplication1.Models
{
    public class LockerApprover
    {
        public int Id { get; set; }

        public int LockerRequestId { get; set; }
        public LockerRequest LockerRequest { get; set; } = null!;

        public string Name { get; set; } = "";
        public string Decision { get; set; } = "Pending";
        public DateTime? DecisionDate { get; set; }
    }
}
