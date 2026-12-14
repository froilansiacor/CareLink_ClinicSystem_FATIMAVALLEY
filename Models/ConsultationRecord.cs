using System.ComponentModel.DataAnnotations;

namespace ClinicSystem.Models
{
    // One consultation record per appointment, written by the doctor.
    // It is the medical history of a patient: diagnosis, advice, prescription and follow-up.
    public class ConsultationRecord
    {
        public int ConsultationRecordId { get; set; }

        public int AppointmentId { get; set; }
        public int PatientId { get; set; }
        public int DoctorId { get; set; }

        [StringLength(200)]
        public string? Diagnosis { get; set; }

        [StringLength(500)]
        [Display(Name = "Doctor's Comment")]
        public string? DoctorComment { get; set; }

        [StringLength(500)]
        public string? Prescription { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Follow-up Date")]
        public DateTime? FollowUpDate { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        public Appointment? Appointment { get; set; }
        public Patient? Patient { get; set; }
        public Doctor? Doctor { get; set; }
    }
}
