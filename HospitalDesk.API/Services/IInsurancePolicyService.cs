
using HospitalDesk.API.DTOs;
using HospitalDesk.API.Models;

namespace HospitalDesk.API.Services
{
    public interface IInsurancePolicyService
    {
        Task<InsurancePolicy?> AddPolicyAsync(
            InsurancePolicyCreateDto dto);

        Task<List<InsurancePolicy>> GetPoliciesAsync();

        Task<InsurancePolicy?> GetPolicyByIdAsync(int id);
    }
}

