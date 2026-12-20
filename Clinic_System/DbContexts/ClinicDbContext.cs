using Clinic_System.Entities;
using Microsoft.EntityFrameworkCore;

namespace Clinic_System.DbContexts
{
    public class ClinicDbContext:DbContext
    {
        public ClinicDbContext(DbContextOptions<ClinicDbContext> options)
            :base(options)
        {           
        }

        public DbSet<Clinic> Clinics { get; set; }
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Patient> Patients { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ClinicDbContext).Assembly);
        }

    }
}
