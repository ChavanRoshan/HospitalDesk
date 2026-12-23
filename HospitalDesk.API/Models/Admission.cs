using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace HospitalDesk.API.Models
{
    public class Admission
    {
        [Key]
        public int AdmissionId { get; set; }

        [ForeignKey("Patient")]
        public int PatientId { get; set; }

        public DateTime AdmissionDate { get; set; }

        public string RoomNumber { get; set; } = string.Empty;

        public string Diagnosis { get; set; } = string.Empty;

        public DateTime? DischargeDate { get; set; }

        public Patient? Patient { get; set; }
    }
}
