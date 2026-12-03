using GLMS.Core.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace GLMS.Core.Data
{
    public class AppDbContext : IdentityDbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Client> Clients { get; set; }
        public DbSet<Contract> Contracts { get; set; }
        public DbSet<ServiceRequest> ServiceRequests { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Contract>()
                .HasOne(c => c.Client)
                .WithMany(cl => cl.Contracts)
                .HasForeignKey(c => c.ClientId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ServiceRequest>()
                .HasOne(sr => sr.Contract)
                .WithMany(c => c.ServiceRequests)
                .HasForeignKey(sr => sr.ContractId)
                .OnDelete(DeleteBehavior.Cascade);

            // Only apply precision for non-SQLite providers
            if (Database.ProviderName != "Microsoft.EntityFrameworkCore.Sqlite")
            {
                modelBuilder.Entity<ServiceRequest>()
                    .Property(sr => sr.CostUSD)
                    .HasPrecision(18, 2);

                modelBuilder.Entity<ServiceRequest>()
                    .Property(sr => sr.CostZAR)
                    .HasPrecision(18, 2);

                modelBuilder.Entity<ServiceRequest>()
                    .Property(sr => sr.ExchangeRateUsed)
                    .HasPrecision(18, 4);
            }
        }
    }
}