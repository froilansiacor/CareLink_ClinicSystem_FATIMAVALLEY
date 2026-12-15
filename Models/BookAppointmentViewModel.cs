using System.ComponentModel.DataAnnotations;

namespace ClinicSystem.Models
{
    
    public class BookAppointmentViewModel
    {
        [Required(ErrorMessage = "Please choose a doctor.")]
        [Display(Name = "Doctor")]
        public int? DoctorId { get; set; }

        [Required(ErrorMessage = "Please pick a date and time.")]
        [DataType(DataType.DateTime)]
        [Display(Name = "Date & Time")]
        public DateTime? AppointmentDate { get; set; }

        [Required(ErrorMessage = "Please tell the doctor why you are visiting.")]
        [StringLength(200, ErrorMessage = "Reason must be 200 characters or fewer.")]
        [Display(Name = "Reason for visit")]
        public string Reason { get; set; }
    }
}
