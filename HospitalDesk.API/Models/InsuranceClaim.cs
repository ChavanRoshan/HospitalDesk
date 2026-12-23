
using System.ComponentModel.DataAnnotations;

namespace HospitalDesk.API.Models
{
    public class InsuranceClaim
    {
        [Key]
        public int ClaimId { get; set; }

        public int AdmissionId { get; set; }

        public int InsurancePolicyId { get; set; }

        public decimal ClaimAmount { get; set; }

        public DateTime ClaimDate { get; set; }

        public string ClaimStatus { get; set; } = "Pending";

        public Admission? Admission { get; set; }

        public InsurancePolicy? InsurancePolicy { get; set; }
    }
}

