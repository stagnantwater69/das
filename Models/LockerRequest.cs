using System;
using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class LockerRequest
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = "";

        [Required]
        public string IdNumber { get; set; } = "";

        [Required]
        public string LockerNumber { get; set; } = "";

        [Required]
        public string Semester { get; set; } = "";

        [Required]
        public string ContactNumber { get; set; } = "";

        // Instead of IFormFile, store just the path/filename
        public string? StudyLoadPath { get; set; }

        public bool Terms { get; set; }

        // Approver info
        public string? ApprovedBy { get; set; }
        public string Status { get; set; } = "Pending";

        public DateTime DateRequested { get; set; } = DateTime.Now;
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public List<LockerApprover> Approvers { get; set; } = new();

    }
}
