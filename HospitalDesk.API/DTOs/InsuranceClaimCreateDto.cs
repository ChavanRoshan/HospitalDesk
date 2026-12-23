
using System.ComponentModel.DataAnnotations;

namespace HospitalDesk.API.DTOs
{
    public class InsuranceClaimCreateDto
    {
        [Required]
        public int AdmissionId { get; set; }

        [Required]
        public int InsurancePolicyId { get; set; }

        [Range(1, 100000000)]
        public decimal ClaimAmount { get; set; }

        public DateTime ClaimDate { get; set; }
    }
}

