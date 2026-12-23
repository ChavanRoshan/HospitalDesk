using HospitalDesk.API.Models;
using Microsoft.EntityFrameworkCore;

namespace HospitalDesk.API.Data
{
    public class HospitalDbContext : DbContext
    {
        public HospitalDbContext(DbContextOptions<HospitalDbContext> options) : base(options) { }   

        public DbSet<Patient> Patients { get; set; }
        public DbSet<Admission> Admissions { get; set; }
        public DbSet<InsurancePolicy> InsurancePolicies { get; set; }

        public DbSet<InsuranceClaim> InsuranceClaims { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<InsurancePolicy>()
                .Property(p => p.SumInsured)
                .HasPrecision(18, 2);

            modelBuilder.Entity<InsuranceClaim>()
    .HasOne(c => c.Admission)
    .WithMany()
    .HasForeignKey(c => c.AdmissionId)
    .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<InsuranceClaim>()
                .HasOne(c => c.InsurancePolicy)
                .WithMany()
                .HasForeignKey(c => c.InsurancePolicyId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<InsuranceClaim>()
    .Property(c => c.ClaimAmount)
    .HasPrecision(18, 2);
        }
    }
}
