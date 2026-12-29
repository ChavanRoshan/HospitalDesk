
using HospitalDesk.API.DTOs;
using HospitalDesk.API.Models;
using HospitalDesk.API.Repositories;

namespace HospitalDesk.API.Services
{
    public class InsuranceClaimService : IInsuranceClaimService
    {
        private readonly IInsuranceClaimRepository _claimRepository;
        private readonly IAdmissionRepository _admissionRepository;
        private readonly IInsurancePolicyRepository _policyRepository;

        public InsuranceClaimService(
            IInsuranceClaimRepository claimRepository,
            IAdmissionRepository admissionRepository,
            IInsurancePolicyRepository policyRepository)
        {
            _claimRepository = claimRepository;
            _admissionRepository = admissionRepository;
            _policyRepository = policyRepository;
        }

        // Add Claim
        public async Task<InsuranceClaim?> AddClaimAsync(
            InsuranceClaimCreateDto dto)
        {
            // Check Admission Exists
            var admission = await _admissionRepository
                .GetByIdAsync(dto.AdmissionId);

            if (admission == null)
            {
                return null;
            }

            // Check Insurance Policy Exists
            var policy = await _policyRepository
                .GetByIdAsync(dto.InsurancePolicyId);

            if (policy == null)
            {
                return null;
            }

            var claim = new InsuranceClaim
            {
                AdmissionId = dto.AdmissionId,
                InsurancePolicyId = dto.InsurancePolicyId,
                ClaimAmount = dto.ClaimAmount,
                ClaimDate = dto.ClaimDate,
                ClaimStatus = "Pending"
            };

            await _claimRepository.AddAsync(claim);

            return claim;
        }

        // Get All Claims
        //public async Task<List<InsuranceClaim>> GetClaimsAsync()
        //{
        //    return await _claimRepository.GetAllAsync();
        //}

        public async Task<PagedResponseDto<InsuranceClaim>> GetClaimsAsync(
           int pageNumber,
           int pageSize)
        {
            var claims = await _claimRepository.GetAllAsync(
                pageNumber, pageSize);

            var totalRecords = await _claimRepository.GetTotalCountAsync();

            var totalPages = (int)Math.Ceiling(
                (double)totalRecords / pageSize);

            return new PagedResponseDto<InsuranceClaim>
            {
                Data = claims,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalRecords = totalRecords,
                TotalPages = totalPages
            };
        }




        // Get Claim By Id
        public async Task<InsuranceClaim?> GetClaimByIdAsync(int id)
        {
            return await _claimRepository.GetByIdAsync(id);
        }
    }
}

