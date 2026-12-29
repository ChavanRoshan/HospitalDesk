
using HospitalDesk.API.DTOs;
using HospitalDesk.API.Models;

namespace HospitalDesk.API.Services
{
    public interface IInsuranceClaimService
    {
        Task<InsuranceClaim?> AddClaimAsync(
            InsuranceClaimCreateDto dto);

     

        Task<PagedResponseDto<InsuranceClaim>> GetClaimsAsync(int pageIndex,int pageLength);


        Task<InsuranceClaim?> GetClaimByIdAsync(int id);
    }
}

