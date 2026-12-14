using ClinicSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace ClinicSystem.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<ConsultationRecord> ConsultationRecords { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Patient>(e =>
            {
                e.Property(p => p.DateOfBirth).HasColumnType("date");
                e.Property(p => p.Phone).HasMaxLength(20);
                e.Ignore(p => p.FullName);
                e.Ignore(p => p.Age);

                // The app blocks deleting a patient who still has appointments
                e.HasMany(p => p.Appointments)
                 .WithOne(a => a.Patient)
                 .HasForeignKey(a => a.PatientId)
                 .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Doctor>(e =>
            {
                e.HasMany<Appointment>()
                 .WithOne(a => a.Doctor)
                 .HasForeignKey(a => a.DoctorId)
                 .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Appointment>(e =>
            {
                e.HasIndex(a => new { a.DoctorId, a.AppointmentDate });
            });

            modelBuilder.Entity<ConsultationRecord>(e =>
            {
                // One record per appointment; it is removed together with its appointment
                e.HasIndex(c => c.AppointmentId).IsUnique();
                e.HasOne(c => c.Appointment).WithOne()
                 .HasForeignKey<ConsultationRecord>(c => c.AppointmentId)
                 .OnDelete(DeleteBehavior.Cascade);
                e.HasOne(c => c.Patient).WithMany()
                 .HasForeignKey(c => c.PatientId)
                 .OnDelete(DeleteBehavior.Restrict);
                e.HasOne(c => c.Doctor).WithMany()
                 .HasForeignKey(c => c.DoctorId)
                 .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<User>(e =>
            {
                e.HasIndex(u => u.Username).IsUnique();
            });

            // Sample data (doctors, patients, logins, appointments) is NOT in the migration.
            // It is added when the app starts, by Data/DbSeeder.cs.
        }
    }
}
