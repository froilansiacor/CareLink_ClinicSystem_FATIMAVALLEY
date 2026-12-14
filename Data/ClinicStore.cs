using System.Security.Cryptography;
using System.Text;
using ClinicSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace ClinicSystem.Data
{
    /// <summary>
    /// Data access for the clinic. Same methods as the old in-memory store,
    /// but now every read and write goes to MySQL through ApplicationDbContext.
    /// Registered as a scoped service (one per web request).
    /// </summary>
    public class ClinicStore
    {
        private readonly ApplicationDbContext _db;

        public ClinicStore(ApplicationDbContext db)
        {
            _db = db;
        }

        // ---------- Users ----------

        public static string Hash(string input) =>
            Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(input))).ToLowerInvariant();

        // The role must match too, so a patient can't sign in through the admin form (and vice versa).
        // MySQL's default collation ignores letter case, so the username match is not case-sensitive.
        public User ValidateUser(string username, string password, string role)
        {
            var hash = Hash(password);
            return _db.Users
                .Where(u => u.Username == username && u.PasswordHash == hash)
                .AsEnumerable()
                .FirstOrDefault(u => u.Role == role);
        }

        // ---------- Patients ----------

        public List<Patient> GetPatients(string search = null)
        {
            IQueryable<Patient> q = _db.Patients;
            if (!string.IsNullOrWhiteSpace(search))
            {
                q = q.Where(p =>
                    p.FirstName.Contains(search) ||
                    p.LastName.Contains(search) ||
                    p.Phone.Contains(search));
            }
            return q.OrderBy(p => p.LastName).ThenBy(p => p.FirstName).ToList();
        }

        public Patient GetPatient(int id)
        {
            return _db.Patients
                .Include(p => p.Appointments).ThenInclude(a => a.Doctor)
                .FirstOrDefault(p => p.PatientId == id);
        }

        public void AddPatient(Patient p)
        {
            _db.Patients.Add(p);
            _db.SaveChanges();
        }

        public bool UpdatePatient(Patient p)
        {
            var existing = _db.Patients.FirstOrDefault(x => x.PatientId == p.PatientId);
            if (existing == null) return false;
            existing.FirstName = p.FirstName;
            existing.LastName = p.LastName;
            existing.DateOfBirth = p.DateOfBirth;
            existing.Gender = p.Gender;
            existing.Phone = p.Phone;
            existing.Email = p.Email;
            existing.Address = p.Address;

            // Keep the patient's login name in step with the record
            foreach (var u in _db.Users.Where(u => u.PatientId == p.PatientId))
                u.FullName = existing.FullName;

            _db.SaveChanges();
            return true;
        }

        // Only Pending and Accepted appointments are "ongoing". Cancelled, declined and
        // completed ones are history and must not stop the patient from being deleted.
        public int ActiveAppointmentCount(int patientId) =>
            _db.Appointments.Count(a => a.PatientId == patientId &&
                (a.Status == AppointmentStatus.Pending || a.Status == AppointmentStatus.Accepted));

        public int HistoryCount(int patientId) =>
            _db.Appointments.Count(a => a.PatientId == patientId);

        // Deletes the patient together with their history (past appointments, consultation
        // records) and their login. Call ActiveAppointmentCount first: this does not check it.
        public bool DeletePatient(int id)
        {
            var patient = _db.Patients.FirstOrDefault(p => p.PatientId == id);
            if (patient == null) return false;

            using var tx = _db.Database.BeginTransaction();
            _db.ConsultationRecords.RemoveRange(_db.ConsultationRecords.Where(c => c.PatientId == id));
            _db.Appointments.RemoveRange(_db.Appointments.Where(a => a.PatientId == id));
            _db.Users.RemoveRange(_db.Users.Where(u => u.PatientId == id));
            _db.Patients.Remove(patient);
            _db.SaveChanges();
            tx.Commit();
            return true;
        }

        // ---------- Doctors ----------

        public List<Doctor> GetDoctors() =>
            _db.Doctors.OrderBy(d => d.FullName).ToList();

        // Creates the doctor record and the Doctor login together (all or nothing)
        public User RegisterDoctor(DoctorRegisterViewModel m)
        {
            using var tx = _db.Database.BeginTransaction();

            var doctor = new Doctor
            {
                FullName = m.FullName.Trim(),
                Specialty = m.Specialty.Trim(),
                Phone = m.Phone.Trim(),
                Email = string.IsNullOrWhiteSpace(m.Email) ? null : m.Email.Trim()
            };
            _db.Doctors.Add(doctor);
            _db.SaveChanges(); // gives the doctor its DoctorId

            var user = new User
            {
                Username = m.Username.Trim(),
                PasswordHash = Hash(m.Password),
                FullName = doctor.FullName,
                Role = "Doctor",
                DoctorId = doctor.DoctorId
            };
            _db.Users.Add(user);
            _db.SaveChanges();

            tx.Commit();
            return user;
        }

        public Doctor GetDoctor(int id) =>
            _db.Doctors.FirstOrDefault(d => d.DoctorId == id);

        // ---------- Appointments ----------

        private IQueryable<Appointment> AppointmentsWithPeople() =>
            _db.Appointments.Include(a => a.Patient).Include(a => a.Doctor);

        public List<Appointment> GetAppointments(string status = null)
        {
            var q = AppointmentsWithPeople();
            if (!string.IsNullOrEmpty(status)) q = q.Where(a => a.Status == status);
            return q.OrderByDescending(a => a.AppointmentDate).ToList();
        }

        public Appointment GetAppointment(int id) =>
            AppointmentsWithPeople().FirstOrDefault(x => x.AppointmentId == id);

        public void AddAppointment(Appointment a)
        {
            _db.Appointments.Add(a);
            _db.SaveChanges();
        }

        public bool UpdateAppointment(Appointment a)
        {
            var existing = _db.Appointments.FirstOrDefault(x => x.AppointmentId == a.AppointmentId);
            if (existing == null) return false;
            existing.PatientId = a.PatientId;
            existing.DoctorId = a.DoctorId;
            existing.AppointmentDate = a.AppointmentDate;
            existing.Reason = a.Reason;
            existing.Status = a.Status;
            existing.Notes = a.Notes;

            // Keep the consultation record pointing at the right people
            var record = _db.ConsultationRecords.FirstOrDefault(c => c.AppointmentId == a.AppointmentId);
            if (record != null) { record.PatientId = a.PatientId; record.DoctorId = a.DoctorId; }

            _db.SaveChanges();
            return true;
        }

        public bool DeleteAppointment(int id)
        {
            var a = _db.Appointments.FirstOrDefault(x => x.AppointmentId == id);
            if (a == null) return false;
            _db.Appointments.Remove(a);
            _db.SaveChanges();
            return true;
        }

        // Same doctor, same time, not cancelled or declined
        public bool HasConflict(Appointment a) =>
            _db.Appointments.Any(x =>
                x.DoctorId == a.DoctorId &&
                x.AppointmentDate == a.AppointmentDate &&
                x.Status != AppointmentStatus.Cancelled &&
                x.Status != AppointmentStatus.Declined &&
                x.AppointmentId != a.AppointmentId);

        // ---------- Registration and patient self-service ----------

        public bool UsernameExists(string username) =>
            _db.Users.Any(u => u.Username == username);

        // Creates the patient record and the login together (all or nothing)
        public User RegisterPatient(RegisterViewModel m)
        {
            using var tx = _db.Database.BeginTransaction();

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
            _db.Patients.Add(patient);
            _db.SaveChanges(); // gives the patient its PatientId

            var user = new User
            {
                Username = m.Username.Trim(),
                PasswordHash = Hash(m.Password),
                FullName = patient.FullName,
                Role = "Patient",
                PatientId = patient.PatientId
            };
            _db.Users.Add(user);
            _db.SaveChanges();

            tx.Commit();
            return user;
        }

        // A patient can only cancel their own Pending or Accepted appointment
        public bool CancelPatientAppointment(int id, int patientId)
        {
            var a = _db.Appointments.FirstOrDefault(x => x.AppointmentId == id && x.PatientId == patientId);
            if (a == null) return false;
            if (a.Status != AppointmentStatus.Pending && a.Status != AppointmentStatus.Accepted) return false;
            a.Status = AppointmentStatus.Cancelled;
            _db.SaveChanges();
            return true;
        }

        // ---------- Doctor portal ----------

        public List<Appointment> GetDoctorAppointments(int doctorId) =>
            AppointmentsWithPeople().Where(a => a.DoctorId == doctorId).ToList();

        // Returns null when the appointment does not belong to this doctor
        public Appointment GetDoctorAppointment(int id, int doctorId) =>
            AppointmentsWithPeople().FirstOrDefault(x => x.AppointmentId == id && x.DoctorId == doctorId);

        public bool SetStatus(int id, int doctorId, string status, string comment = null)
        {
            var a = _db.Appointments.FirstOrDefault(x => x.AppointmentId == id && x.DoctorId == doctorId);
            if (a == null) return false;
            a.Status = status;
            if (!string.IsNullOrWhiteSpace(comment)) a.DoctorComment = comment.Trim();
            _db.SaveChanges();
            return true;
        }

        // Saves the doctor's comment and prescription on the appointment (the patient reads these)
        // and also keeps the full consultation record (diagnosis, follow-up) in its own table.
        public bool SaveConsultation(int id, int doctorId, string diagnosis, string comment, string prescription,
                                     DateTime? followUpDate, bool markCompleted)
        {
            var a = _db.Appointments.FirstOrDefault(x => x.AppointmentId == id && x.DoctorId == doctorId);
            if (a == null) return false;

            static string? Clean(string s) => string.IsNullOrWhiteSpace(s) ? null : s.Trim();

            a.DoctorComment = Clean(comment);
            a.Prescription = Clean(prescription);
            if (markCompleted) a.Status = AppointmentStatus.Completed;

            var record = _db.ConsultationRecords.FirstOrDefault(c => c.AppointmentId == id);
            if (record == null)
            {
                record = new ConsultationRecord
                {
                    AppointmentId = a.AppointmentId,
                    PatientId = a.PatientId,
                    DoctorId = a.DoctorId,
                    CreatedAt = DateTime.Now
                };
                _db.ConsultationRecords.Add(record);
            }
            record.Diagnosis = Clean(diagnosis);
            record.DoctorComment = a.DoctorComment;
            record.Prescription = a.Prescription;
            record.FollowUpDate = followUpDate?.Date;
            record.UpdatedAt = DateTime.Now;

            _db.SaveChanges();
            return true;
        }

        public ConsultationRecord? GetConsultationRecord(int appointmentId) =>
            _db.ConsultationRecords.FirstOrDefault(c => c.AppointmentId == appointmentId);

        // A patient's medical history, newest first
        public List<ConsultationRecord> GetPatientConsultations(int patientId) =>
            _db.ConsultationRecords
                .Include(c => c.Doctor)
                .Include(c => c.Appointment)
                .Where(c => c.PatientId == patientId)
                .OrderByDescending(c => c.CreatedAt)
                .ToList();

        // ---------- Dashboard counters ----------

        public int PatientCount => _db.Patients.Count();
        public int DoctorCount => _db.Doctors.Count();

        public int TodayCount
        {
            get
            {
                var start = DateTime.Today;
                var end = start.AddDays(1);
                return _db.Appointments.Count(a => a.AppointmentDate >= start && a.AppointmentDate < end);
            }
        }

        public int PendingCount =>
            _db.Appointments.Count(a => a.Status == AppointmentStatus.Pending);
    }
}
