
using HospitalDesk.API.DTOs;

namespace HospitalDesk.API.Services
{
    public interface IDashboardService
    {
        Task<DashboardResponseDto> GetDashboardDataAsync();
    }
}

