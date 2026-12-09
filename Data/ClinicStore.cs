using System.Security.Cryptography;
using System.Text;
using ClinicSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace ClinicSystem.Data
{
    /// <summary>
    /// MySQL-backed store. Same public methods as the old in-memory version,
    /// so the controllers and views work unchanged.
    /// </summary>
    public class ClinicStore
    {
        private readonly IDbContextFactory<ClinicDbContext> _factory;

        public ClinicStore(IDbContextFactory<ClinicDbContext> factory)
        {
            _factory = factory;
        }

        private ClinicDbContext Db() => _factory.CreateDbContext();

        // ---------- Users ----------

        public static string Hash(string input) =>
            Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(input))).ToLowerInvariant();

        // The role must match too, so a patient can't sign in through the admin form (and vice versa)
        public User ValidateUser(string username, string password, string role)
        {
            var hash = Hash(password);
            using var db = Db();
            return db.Users.AsNoTracking()
                .FirstOrDefault(u => u.Username == username && u.PasswordHash == hash && u.Role == role);
        }

        // ---------- Patients ----------

        public List<Patient> GetPatients(string search = null)
        {
            using var db = Db();
            IQueryable<Patient> q = db.Patients.AsNoTracking();
            if (!string.IsNullOrWhiteSpace(search))
            {
                q = q.Where(p => p.FirstName.Contains(search) ||
                                 p.LastName.Contains(search) ||
                                 p.Phone.Contains(search));
            }
            return q.OrderBy(p => p.LastName).ThenBy(p => p.FirstName).ToList();
        }

        public Patient GetPatient(int id)
        {
            using var db = Db();
            var p = db.Patients.AsNoTracking()
                .Include(x => x.Appointments).ThenInclude(a => a.Doctor)
                .FirstOrDefault(x => x.PatientId == id);
            if (p == null) return null;
            foreach (var a in p.Appointments) a.Patient = p;
            return p;
        }

        public void AddPatient(Patient p)
        {
            using var db = Db();
            p.Appointments = new List<Appointment>();
            db.Patients.Add(p);
            db.SaveChanges();
        }

        public bool UpdatePatient(Patient p)
        {
            using var db = Db();
            var existing = db.Patients.FirstOrDefault(x => x.PatientId == p.PatientId);
            if (existing == null) return false;
            existing.FirstName = p.FirstName;
            existing.LastName = p.LastName;
            existing.DateOfBirth = p.DateOfBirth;
            existing.Gender = p.Gender;
            existing.Phone = p.Phone;
            existing.Email = p.Email;
            existing.Address = p.Address;
            db.SaveChanges();
            return true;
        }

        public bool PatientHasAppointments(int id)
        {
            using var db = Db();
            return db.Appointments.Any(a => a.PatientId == id);
        }

        public bool DeletePatient(int id)
        {
            using var db = Db();
            return db.Patients.Where(p => p.PatientId == id).ExecuteDelete() > 0;
        }

        // ---------- Doctors ----------

        public List<Doctor> GetDoctors()
        {
            using var db = Db();
            return db.Doctors.AsNoTracking().OrderBy(d => d.FullName).ToList();
        }

        public Doctor GetDoctor(int id)
        {
            using var db = Db();
            return db.Doctors.AsNoTracking().FirstOrDefault(d => d.DoctorId == id);
        }

        // ---------- Appointments ----------

        public List<Appointment> GetAppointments(string status = null)
        {
            using var db = Db();
            IQueryable<Appointment> q = db.Appointments.AsNoTracking()
                .Include(a => a.Patient).Include(a => a.Doctor);
            if (!string.IsNullOrEmpty(status)) q = q.Where(a => a.Status == status);
            return q.OrderByDescending(a => a.AppointmentDate).ToList();
        }

        public Appointment GetAppointment(int id)
        {
            using var db = Db();
            return db.Appointments.AsNoTracking()
                .Include(a => a.Patient).Include(a => a.Doctor)
                .FirstOrDefault(x => x.AppointmentId == id);
        }

        public void AddAppointment(Appointment a)
        {
            using var db = Db();
            a.Patient = null;   // only the ids are saved
            a.Doctor = null;
            db.Appointments.Add(a);
            db.SaveChanges();
        }

        public bool UpdateAppointment(Appointment a)
        {
            using var db = Db();
            var existing = db.Appointments.FirstOrDefault(x => x.AppointmentId == a.AppointmentId);
            if (existing == null) return false;
            existing.PatientId = a.PatientId;
            existing.DoctorId = a.DoctorId;
            existing.AppointmentDate = a.AppointmentDate;
            existing.Reason = a.Reason;
            existing.Status = a.Status;
            existing.Notes = a.Notes;
            db.SaveChanges();
            return true;
        }

        public bool DeleteAppointment(int id)
        {
            using var db = Db();
            return db.Appointments.Where(a => a.AppointmentId == id).ExecuteDelete() > 0;
        }

        // Same doctor, same time, not cancelled
        public bool HasConflict(Appointment a)
        {
            using var db = Db();
            return db.Appointments.Any(x =>
                x.DoctorId == a.DoctorId &&
                x.AppointmentDate == a.AppointmentDate &&
                x.Status != AppointmentStatus.Cancelled &&
                x.Status != AppointmentStatus.Declined &&
                x.AppointmentId != a.AppointmentId);
        }

        // ---------- Registration and patient self-service ----------

        public bool UsernameExists(string username)
        {
            using var db = Db();
            return db.Users.Any(u => u.Username == username);
        }

        // Creates the patient record and the login together (one transaction)
        public User RegisterPatient(RegisterViewModel m)
        {
            using var db = Db();
            using var tx = db.Database.BeginTransaction();

            var patient = new Patient
            {
                FirstName = m.FirstName.Trim(),
                LastName = m.LastName.Trim(),
                DateOfBirth = m.DateOfBirth.Value.Date,
                Gender = m.Gender,
                Phone = m.Phone.Trim(),
                Email = string.IsNullOrWhiteSpace(m.Email) ? null : m.Email.Trim(),
                Address = string.IsNullOrWhiteSpace(m.Address) ? null : m.Address.Trim()
            };
            db.Patients.Add(patient);
            db.SaveChanges();           // gets the new PatientId

            var user = new User
            {
                Username = m.Username.Trim(),
                PasswordHash = Hash(m.Password),
                FullName = patient.FullName,
                Role = "Patient",
                PatientId = patient.PatientId
            };
            db.Users.Add(user);
            db.SaveChanges();

            tx.Commit();
            return user;
        }

        // A patient can only cancel their own Pending or Accepted appointment
        public bool CancelPatientAppointment(int id, int patientId)
        {
            using var db = Db();
            var a = db.Appointments.FirstOrDefault(x => x.AppointmentId == id && x.PatientId == patientId);
            if (a == null) return false;
            if (a.Status != AppointmentStatus.Pending && a.Status != AppointmentStatus.Accepted) return false;
            a.Status = AppointmentStatus.Cancelled;
            db.SaveChanges();
            return true;
        }

        // ---------- Doctor portal ----------

        public List<Appointment> GetDoctorAppointments(int doctorId)
        {
            using var db = Db();
            return db.Appointments.AsNoTracking()
                .Include(a => a.Patient).Include(a => a.Doctor)
                .Where(a => a.DoctorId == doctorId)
                .ToList();
        }

        // Returns null when the appointment does not belong to this doctor
        public Appointment GetDoctorAppointment(int id, int doctorId)
        {
            using var db = Db();
            return db.Appointments.AsNoTracking()
                .Include(a => a.Patient).Include(a => a.Doctor)
                .FirstOrDefault(x => x.AppointmentId == id && x.DoctorId == doctorId);
        }

        public bool SetStatus(int id, int doctorId, string status, string comment = null)
        {
            using var db = Db();
            var a = db.Appointments.FirstOrDefault(x => x.AppointmentId == id && x.DoctorId == doctorId);
            if (a == null) return false;
            a.Status = status;
            if (!string.IsNullOrWhiteSpace(comment)) a.DoctorComment = comment.Trim();
            db.SaveChanges();
            return true;
        }

        public bool SaveConsultation(int id, int doctorId, string comment, string prescription, bool markCompleted)
        {
            using var db = Db();
            var a = db.Appointments.FirstOrDefault(x => x.AppointmentId == id && x.DoctorId == doctorId);
            if (a == null) return false;
            a.DoctorComment = string.IsNullOrWhiteSpace(comment) ? null : comment.Trim();
            a.Prescription = string.IsNullOrWhiteSpace(prescription) ? null : prescription.Trim();
            if (markCompleted) a.Status = AppointmentStatus.Completed;
            db.SaveChanges();
            return true;
        }

        // ---------- Dashboard counters ----------

        public int PatientCount { get { using var db = Db(); return db.Patients.Count(); } }
        public int DoctorCount  { get { using var db = Db(); return db.Doctors.Count(); } }

        public int TodayCount
        {
            get
            {
                var start = DateTime.Today;
                var end = start.AddDays(1);
                using var db = Db();
                return db.Appointments.Count(a => a.AppointmentDate >= start && a.AppointmentDate < end);
            }
        }

        public int PendingCount
        {
            get { using var db = Db(); return db.Appointments.Count(a => a.Status == AppointmentStatus.Pending); }
        }
    }
}
