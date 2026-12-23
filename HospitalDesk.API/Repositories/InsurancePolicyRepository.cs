
using HospitalDesk.API.Data;
using HospitalDesk.API.Models;
using Microsoft.EntityFrameworkCore;

namespace HospitalDesk.API.Repositories
{
    public class InsurancePolicyRepository : IInsurancePolicyRepository
    {
        private readonly HospitalDbContext _context;

        public InsurancePolicyRepository(HospitalDbContext context)
        {
            _context = context;
        }

        // Add Insurance Policy
        public async Task<InsurancePolicy> AddAsync(InsurancePolicy policy)
        {
            _context.InsurancePolicies.Add(policy);

            await _context.SaveChangesAsync();

            return policy;
        }

        // Get Policy By Id
        public async Task<InsurancePolicy?> GetByIdAsync(int id)
        {
            return await _context.InsurancePolicies
                .Include(p => p.Patient)
                .FirstOrDefaultAsync(p => p.InsurancePolicyId == id);
        }

        // Get All Policies
        public async Task<List<InsurancePolicy>> GetAllAsync()
        {
            return await _context.InsurancePolicies
                .Include(p => p.Patient)
                .ToListAsync();
        }
    }
}
