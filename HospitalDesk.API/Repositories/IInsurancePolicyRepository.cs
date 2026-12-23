
using HospitalDesk.API.Models;

namespace HospitalDesk.API.Repositories
{
    public interface IInsurancePolicyRepository
    {
        Task<InsurancePolicy> AddAsync(InsurancePolicy policy);

        Task<InsurancePolicy?> GetByIdAsync(int id);

        Task<List<InsurancePolicy>> GetAllAsync();
    }
}

