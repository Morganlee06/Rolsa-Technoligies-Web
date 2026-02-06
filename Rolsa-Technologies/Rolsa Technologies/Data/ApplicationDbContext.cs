using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Rolsa_Technologies.Models;

namespace Rolsa_Technologies.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<Rolsa_Technologies.Models.CarbonFootprintCalculator> CarbonFootprintCalculator { get; set; } = default!;
        public DbSet<Rolsa_Technologies.Models.ConsultationRequest> ConsultationRequest { get; set; } = default!;
        public DbSet<Rolsa_Technologies.Models.EnergyUsageTracker> EnergyUsageTracker { get; set; } = default!;
        public DbSet<Rolsa_Technologies.Models.InstallationsRequest> InstallationsRequest { get; set; } = default!;
    }
}
