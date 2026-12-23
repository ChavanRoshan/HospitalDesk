using System.ComponentModel.DataAnnotations;

namespace HospitalDesk.API.DTOs
{
   
        public class AdmissionCreateDto
        {
            [Required]
            public int PatientId { get; set; }

            public DateTime AdmissionDate { get; set; }

            [Required]
            public string RoomNumber { get; set; } = string.Empty;

            [Required]
            public string Diagnosis { get; set; } = string.Empty;
        }
}

