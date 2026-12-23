using System.ComponentModel.DataAnnotations;

namespace HospitalDesk.API.Models
{
    public class InsurancePolicy
    {
        [Key]
        public int InsurancePolicyId { get; set; }

        public int PatientId { get; set; }

        public string InsuranceProvider { get; set; } = string.Empty;

        public string PolicyNumber { get; set; } = string.Empty;

        public decimal SumInsured { get; set; }

        public DateTime PolicyStartDate { get; set; }

        public DateTime PolicyEndDate { get; set; }

        public Patient? Patient { get; set; }
    }
}
