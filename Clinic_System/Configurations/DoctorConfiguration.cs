using Clinic_System.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Clinic_System.Configurations
{
    public class DoctorConfiguration : IEntityTypeConfiguration<Doctor>
    {
        public void Configure(EntityTypeBuilder<Doctor> builder)
        {
            builder.Property(d => d.FullName).IsRequired().HasMaxLength(100);
            builder.Property(d => d.Phone).IsRequired().HasMaxLength(20);
            builder.HasIndex(d => d.Phone).IsUnique();
            builder.Property(d => d.Email).IsRequired().HasMaxLength(100);
            builder.HasIndex(d => d.Email).IsUnique();
            builder.Property(d => d.Title).HasConversion<string>().HasMaxLength(20);


        }
    }
}
