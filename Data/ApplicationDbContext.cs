using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;

namespace WebApplication1.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Student> Students { get; set; }
        public DbSet<Account> Accounts { get; set; }
        public DbSet<Reservation> Reservations { get; set; }
        public DbSet<ReservationApprover> ReservationApprovers { get; set; }
        public DbSet<GatePass> GatePass { get; set; }        // GatePass table
        public DbSet<GatePassApprover> GatePassApprovers { get; set; } // GatePassApprover table
        public DbSet<LockerRequest> LockerRequests { get; set; }
        public DbSet<LockerApprover> LockerApprovers { get; set; }  // ✅ Add this

        public DbSet<ActivityLogEntity> ActivityLogs { get; set; }
    }
}
