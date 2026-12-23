
using HospitalDesk.API.Data;
using HospitalDesk.API.DTOs;
using Microsoft.EntityFrameworkCore;

namespace HospitalDesk.API.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly HospitalDbContext _context;

        public DashboardService(HospitalDbContext context)
        {
            _context = context;
        }

        public async Task<DashboardResponseDto> GetDashboardDataAsync()
        {
            var dashboard = new DashboardResponseDto
            {
                TotalClaims = await _context.InsuranceClaims.CountAsync(),

                ApprovedClaims = await _context.InsuranceClaims
                    .CountAsync(c => c.ClaimStatus == "Approved"),

                InProcessClaims = await _context.InsuranceClaims
                    .CountAsync(c => c.ClaimStatus == "InProcess"),

                RejectedClaims = await _context.InsuranceClaims
                    .CountAsync(c => c.ClaimStatus == "Rejected")
            };

            return dashboard;
        }
    }
}

