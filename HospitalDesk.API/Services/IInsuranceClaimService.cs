
using HospitalDesk.API.DTOs;
using HospitalDesk.API.Models;

namespace HospitalDesk.API.Services
{
    public interface IInsuranceClaimService
    {
        Task<InsuranceClaim?> AddClaimAsync(
            InsuranceClaimCreateDto dto);

        // Task<List<InsuranceClaim>> GetClaimsAsync();

        Task<PagedResponseDto<InsuranceClaim>> GetClaimsAsync(
           int pageNumber,
           int pageSize);


        Task<InsuranceClaim?> GetClaimByIdAsync(int id);
    }
}

