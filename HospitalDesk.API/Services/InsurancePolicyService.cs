
using HospitalDesk.API.DTOs;
using HospitalDesk.API.Models;
using HospitalDesk.API.Repositories;

namespace HospitalDesk.API.Services
{
    public class InsurancePolicyService : IInsurancePolicyService
    {
        private readonly IInsurancePolicyRepository _policyRepository;
        private readonly IPatientRepository _patientRepository;

        public InsurancePolicyService(
            IInsurancePolicyRepository policyRepository,
            IPatientRepository patientRepository)
        {
            _policyRepository = policyRepository;
            _patientRepository = patientRepository;
        }

        // Add Insurance Policy
        public async Task<InsurancePolicy?> AddPolicyAsync(
            InsurancePolicyCreateDto dto)
        {
            // Check Patient Exists
            var patient = await _patientRepository
                .GetByIdAsync(dto.PatientId);

            if (patient == null)
            {
                return null;
            }

            var policy = new InsurancePolicy
            {
                PatientId = dto.PatientId,
                InsuranceProvider = dto.InsuranceProvider,
                PolicyNumber = dto.PolicyNumber,
                SumInsured = dto.SumInsured,
                PolicyStartDate = dto.PolicyStartDate,
                PolicyEndDate = dto.PolicyEndDate
            };

            await _policyRepository.AddAsync(policy);

            return policy;
        }

        // Get All Policies
        public async Task<List<InsurancePolicy>> GetPoliciesAsync()
        {
            return await _policyRepository.GetAllAsync();
        }

        // Get Policy By Id
        public async Task<InsurancePolicy?> GetPolicyByIdAsync(int id)
        {
            return await _policyRepository.GetByIdAsync(id);
        }
    }
}

