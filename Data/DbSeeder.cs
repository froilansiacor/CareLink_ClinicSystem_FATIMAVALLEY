using ClinicSystem.Models;

namespace ClinicSystem.Data
{
    /// <summary>
    /// Fills empty tables with the sample data the old in-memory store had.
    /// Runs every time the app starts, but only adds what is missing,
    /// so it never creates duplicates and never touches records you added yourself.
    ///
    /// Logins:  admin / admin123
    ///          drsantos, drreyes, drvillanueva, drmendoza, drfernandez / doctor123
    ///          juan, maria / patient123
    /// </summary>
    public static class DbSeeder
    {
        public static void Seed(ApplicationDbContext db)
        {
            // ---------- Doctors ----------
            if (!db.Doctors.Any())
            {
                db.Doctors.AddRange(
                    new Doctor { FullName = "Dr. Maria Santos",   Specialty = "General Medicine", Phone = "0917-111-2233", Email = "maria.santos@carelink.ph" },
                    new Doctor { FullName = "Dr. Jose Reyes",     Specialty = "Pediatrics",       Phone = "0918-222-3344", Email = "jose.reyes@carelink.ph" },
                    new Doctor { FullName = "Dr. Ana Villanueva", Specialty = "Dermatology",      Phone = "0919-333-4455", Email = "ana.villanueva@carelink.ph" },
                    new Doctor { FullName = "Dr. Carlo Mendoza",  Specialty = "Cardiology",       Phone = "0920-444-5566", Email = "carlo.mendoza@carelink.ph" },
                    new Doctor { FullName = "Dr. Liza Fernandez", Specialty = "Dentistry",        Phone = "0921-555-6677", Email = "liza.fernandez@carelink.ph" });
                db.SaveChanges();
            }

            // ---------- Patients ----------
            if (!db.Patients.Any())
            {
                db.Patients.AddRange(
                    new Patient { FirstName = "Juan",     LastName = "Dela Cruz", DateOfBirth = new DateTime(1990, 3, 15), Gender = "Male",   Phone = "0905-123-4567", Email = "juan.delacruz@email.com", Address = "Poblacion, Santa Fe, Cebu" },
                    new Patient { FirstName = "Maria",    LastName = "Garcia",    DateOfBirth = new DateTime(1985, 7, 22), Gender = "Female", Phone = "0906-234-5678", Email = "maria.garcia@email.com",  Address = "Kinatarkan, Santa Fe, Cebu" },
                    new Patient { FirstName = "Pedro",    LastName = "Ramos",     DateOfBirth = new DateTime(2015, 11, 2), Gender = "Male",   Phone = "0907-345-6789", Email = null,                      Address = "Hagdan, Santa Fe, Cebu" },
                    new Patient { FirstName = "Sofia",    LastName = "Lim",       DateOfBirth = new DateTime(1978, 1, 30), Gender = "Female", Phone = "0908-456-7890", Email = "sofia.lim@email.com",     Address = "Talisay, Santa Fe, Cebu" },
                    new Patient { FirstName = "Miguel",   LastName = "Torres",    DateOfBirth = new DateTime(2001, 9, 9),  Gender = "Male",   Phone = "0909-567-8901", Email = "miguel.torres@email.com", Address = "Maricaban, Santa Fe, Cebu" },
                    new Patient { FirstName = "Angelica", LastName = "Cruz",      DateOfBirth = new DateTime(1995, 5, 18), Gender = "Female", Phone = "0910-678-9012", Email = "angelica.cruz@email.com", Address = "Langub, Santa Fe, Cebu" });
                db.SaveChanges();
            }

            var doctors = db.Doctors.ToList();
            var patients = db.Patients.ToList();

            int DocId(string fullName) => doctors.First(d => d.FullName == fullName).DoctorId;
            int PatId(string first, string last) => patients.First(p => p.FirstName == first && p.LastName == last).PatientId;

            // ---------- Logins (each one is added only if its username is missing) ----------
            void AddUser(string username, string password, string fullName, string role, int? patientId = null, int? doctorId = null)
            {
                if (db.Users.Any(u => u.Username == username)) return;
                db.Users.Add(new User
                {
                    Username = username,
                    PasswordHash = ClinicStore.Hash(password),
                    FullName = fullName,
                    Role = role,
                    PatientId = patientId,
                    DoctorId = doctorId
                });
            }

            AddUser("admin", "admin123", "Clinic Administrator", "Admin");

            AddUser("drsantos",     "doctor123", "Dr. Maria Santos",   "Doctor", doctorId: DocId("Dr. Maria Santos"));
            AddUser("drreyes",      "doctor123", "Dr. Jose Reyes",     "Doctor", doctorId: DocId("Dr. Jose Reyes"));
            AddUser("drvillanueva", "doctor123", "Dr. Ana Villanueva", "Doctor", doctorId: DocId("Dr. Ana Villanueva"));
            AddUser("drmendoza",    "doctor123", "Dr. Carlo Mendoza",  "Doctor", doctorId: DocId("Dr. Carlo Mendoza"));
            AddUser("drfernandez",  "doctor123", "Dr. Liza Fernandez", "Doctor", doctorId: DocId("Dr. Liza Fernandez"));

            AddUser("juan",  "patient123", "Juan Dela Cruz", "Patient", patientId: PatId("Juan", "Dela Cruz"));
            AddUser("maria", "patient123", "Maria Garcia",   "Patient", patientId: PatId("Maria", "Garcia"));

            db.SaveChanges();

            // ---------- Appointments (dates are relative to today, so Pending/Accepted ones are always upcoming) ----------
            if (!db.Appointments.Any())
            {
                var d = DateTime.Today;
                var santos = DocId("Dr. Maria Santos");
                var reyes = DocId("Dr. Jose Reyes");
                var villanueva = DocId("Dr. Ana Villanueva");
                var mendoza = DocId("Dr. Carlo Mendoza");
                var fernandez = DocId("Dr. Liza Fernandez");

                var juan = PatId("Juan", "Dela Cruz");
                var maria = PatId("Maria", "Garcia");
                var pedro = PatId("Pedro", "Ramos");
                var sofia = PatId("Sofia", "Lim");
                var miguel = PatId("Miguel", "Torres");
                var angelica = PatId("Angelica", "Cruz");

                db.Appointments.AddRange(
                    new Appointment { PatientId = juan,     DoctorId = santos,     AppointmentDate = d.AddDays(-5).AddHours(9),    Reason = "Annual check-up",         Status = AppointmentStatus.Completed, Notes = "Blood pressure normal.",
                        DoctorComment = "Vital signs are normal. Keep a balanced diet and exercise 3 times a week.", Prescription = "Vitamin C 500 mg, once daily for 30 days." },
                    new Appointment { PatientId = maria,    DoctorId = villanueva, AppointmentDate = d.AddDays(-4).AddHours(10.5), Reason = "Skin rash consultation",  Status = AppointmentStatus.Completed, Notes = "Prescribed topical cream.",
                        DoctorComment = "Mild contact dermatitis. Avoid scented soaps.", Prescription = "Hydrocortisone 1% cream, apply twice daily for 7 days." },
                    new Appointment { PatientId = pedro,    DoctorId = reyes,      AppointmentDate = d.AddDays(-3).AddHours(14),   Reason = "Fever and cough",         Status = AppointmentStatus.Cancelled, Notes = "Patient did not show up." },
                    new Appointment { PatientId = sofia,    DoctorId = mendoza,    AppointmentDate = d.AddDays(1).AddHours(9.5),   Reason = "Chest pain follow-up",    Status = AppointmentStatus.Pending },
                    new Appointment { PatientId = miguel,   DoctorId = fernandez,  AppointmentDate = d.AddDays(1).AddHours(11),    Reason = "Teeth cleaning",          Status = AppointmentStatus.Accepted },
                    new Appointment { PatientId = angelica, DoctorId = santos,     AppointmentDate = d.AddDays(2).AddHours(8.5),   Reason = "Headache and dizziness",  Status = AppointmentStatus.Pending },
                    new Appointment { PatientId = juan,     DoctorId = villanueva, AppointmentDate = d.AddDays(5).AddHours(15),    Reason = "Acne treatment",          Status = AppointmentStatus.Pending },
                    new Appointment { PatientId = maria,    DoctorId = santos,     AppointmentDate = d.AddDays(1).AddHours(14),    Reason = "Lab results review",      Status = AppointmentStatus.Accepted },
                    new Appointment { PatientId = pedro,    DoctorId = santos,     AppointmentDate = d.AddDays(3).AddHours(10),    Reason = "Persistent cough",        Status = AppointmentStatus.Pending });
                db.SaveChanges();
            }

            // ---------- Consultation records ----------
            // Completed appointments that have a comment or prescription but no record yet
            // (covers the sample data and anything saved before this table existed).
            var missing = db.Appointments
                .Where(a => a.Status == AppointmentStatus.Completed &&
                            (a.DoctorComment != null || a.Prescription != null) &&
                            !db.ConsultationRecords.Any(c => c.AppointmentId == a.AppointmentId))
                .ToList();
            foreach (var a in missing)
            {
                db.ConsultationRecords.Add(new ConsultationRecord
                {
                    AppointmentId = a.AppointmentId,
                    PatientId = a.PatientId,
                    DoctorId = a.DoctorId,
                    DoctorComment = a.DoctorComment,
                    Prescription = a.Prescription,
                    CreatedAt = a.AppointmentDate,
                    UpdatedAt = a.AppointmentDate
                });
            }
            if (missing.Count > 0) db.SaveChanges();
        }
    }
}
