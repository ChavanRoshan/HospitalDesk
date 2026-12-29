using HospitalDesk.API.Data;
using HospitalDesk.API.Models;
using Microsoft.EntityFrameworkCore;

namespace HospitalDesk.API.Repositories
{
    public class AdmissionRepository : IAdmissionRepository
    {
        private readonly HospitalDbContext _context;

        public AdmissionRepository(HospitalDbContext context)
        {
            _context = context;
        }

        // Add Admission
        public async Task<Admission> AddAsync(Admission admission)
        {
            _context.Admissions.Add(admission);

            await _context.SaveChangesAsync();

            return admission;
        }

        // Get Admission By Id
        public async Task<Admission?> GetByIdAsync(int id)
        {
            return await _context.Admissions
                .Include(a => a.Patient)
                .FirstOrDefaultAsync(a => a.AdmissionId == id);
        }

        // Get All Admissions
        public async Task<List<Admission>> GetAllAsync(int pageIndex, int pageLength)
        {
            return await _context.Admissions
                .Include(a => a.Patient)
                .Skip((pageIndex - 1) * pageLength)
                .Take(pageLength)
                .ToListAsync();
        }
    }
}
