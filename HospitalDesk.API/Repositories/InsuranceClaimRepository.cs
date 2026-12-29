
using HospitalDesk.API.Data;
using HospitalDesk.API.Models;
using Microsoft.EntityFrameworkCore;

namespace HospitalDesk.API.Repositories
{
    public class InsuranceClaimRepository : IInsuranceClaimRepository
    {
        private readonly HospitalDbContext _context;

        public InsuranceClaimRepository(HospitalDbContext context)
        {
            _context = context;
        }

        // Add Claim
        public async Task<InsuranceClaim> AddAsync(InsuranceClaim claim)
        {
            _context.InsuranceClaims.Add(claim);

            await _context.SaveChangesAsync();

            return claim;
        }

        // Get Claim By Id
        public async Task<InsuranceClaim?> GetByIdAsync(int id)
        {
            return await _context.InsuranceClaims
                .Include(c => c.Admission)
                .Include(c => c.InsurancePolicy)
                .FirstOrDefaultAsync(c => c.ClaimId == id);
        }

        // Get All Claims
        //public async Task<List<InsuranceClaim>> GetAllAsync()
        //{
        //    return await _context.InsuranceClaims
        //        .Include(c => c.Admission)
        //        .Include(c => c.InsurancePolicy)
        //        .ToListAsync();
        //}

        public async Task<List<InsuranceClaim>> GetAllAsync(
            int pageNumber,
            int pageSize)
        {
            return await _context.InsuranceClaims
                .AsNoTracking()
                .Include(c => c.Admission)
                .Include(c => c.InsurancePolicy)
                .OrderBy(c => c.ClaimId)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        // Get Total Claims Count
        public async Task<int> GetTotalCountAsync()
        {
            return await _context.InsuranceClaims.CountAsync();
        }
    }
}

