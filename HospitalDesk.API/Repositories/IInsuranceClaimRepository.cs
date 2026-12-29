
using HospitalDesk.API.Models;

namespace HospitalDesk.API.Repositories
{
    public interface IInsuranceClaimRepository
    {
        Task<InsuranceClaim> AddAsync(InsuranceClaim claim);

        Task<InsuranceClaim?> GetByIdAsync(int id);

       

        Task<List<InsuranceClaim>> GetAllAsync(
          int pageIndex,
          int pageLength);

        Task<int> GetTotalCountAsync();
    }
}

