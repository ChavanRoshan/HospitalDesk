using System.ComponentModel.DataAnnotations;

namespace HospitalDesk.API.DTOs
{
    public class InsurancePolicyCreateDto
    {
        [Required]
        public int PatientId { get; set; }

        [Required]
        public string InsuranceProvider { get; set; } = string.Empty;

        [Required]
        public string PolicyNumber { get; set; } = string.Empty;

        [Range(1, 100000000)]
        public decimal SumInsured { get; set; }

        public DateTime PolicyStartDate { get; set; }

        public DateTime PolicyEndDate { get; set; }
    }
}
