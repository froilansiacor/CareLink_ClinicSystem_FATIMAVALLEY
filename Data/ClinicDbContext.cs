using ClinicSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace ClinicSystem.Data
{
    // Maps the C# models to the MySQL tables created by clinic_db.sql
    public class ClinicDbContext : DbContext
    {
        public ClinicDbContext(DbContextOptions<ClinicDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Appointment> Appointments { get; set; }

        protected override void OnModelCreating(ModelBuilder b)
        {
            b.Entity<Patient>().Property(p => p.Email).IsRequired(false);
            b.Entity<Patient>().Property(p => p.Address).IsRequired(false);
            b.Entity<Doctor>().Property(d => d.Email).IsRequired(false);
            b.Entity<Appointment>().Property(a => a.Notes).IsRequired(false);
            b.Entity<Appointment>().Property(a => a.DoctorComment).IsRequired(false);
            b.Entity<Appointment>().Property(a => a.Prescription).IsRequired(false);
        }
    }
}
