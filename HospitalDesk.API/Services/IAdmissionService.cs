using HospitalDesk.API.DTOs;
using HospitalDesk.API.Models;
namespace HospitalDesk.API.Services
{
    public interface IAdmissionService
    {
        Task<Admission> AddAdmissionAsync(AdmissionCreateDto dto);

        Task<List<Admission>> GetAdmissionsAsync(int pageIndex,int pageLength);

        Task<Admission?> GetAdmissionByIdAsync(int id);
    }
}
