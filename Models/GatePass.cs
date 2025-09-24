using System;
using System.Collections.Generic;

namespace WebApplication1.Models
{
    public class GatePass
    {
        public int Id { get; set; }
        public string UserId { get; set; } // who submitted
        public string FullName { get; set; }
        public string Address { get; set; }
        public string StaffType { get; set; } // NonTeaching or Faculty
        public string Department { get; set; }
        public string CourseYear { get; set; } // optional

        // Vehicle info
        public string VehiclePlateNo { get; set; }
        public DateTime RegistrationExpiryDate { get; set; }
        public string VehicleType { get; set; }
        public string Maker { get; set; }
        public string Color { get; set; }

        // Documents
        public string StudyLoadFile { get; set; } // file path or URL
        public string RegistrationFile { get; set; } // file path or URL

        // Approval info
        public bool AdminApproved { get; set; } = false;
        public DateTime? ApprovalDate { get; set; }
        public string ApprovedBy { get; set; } = "Pending";
        public string Status { get; set; } = "Pending";

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation property
        public List<GatePassApprover> Approvers { get; set; } = new();
    }
}
