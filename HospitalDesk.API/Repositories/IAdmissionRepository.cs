using HospitalDesk.API.Models;
namespace HospitalDesk.API.Repositories
{
    public interface IAdmissionRepository
    {
        Task<Admission> AddAsync(Admission admission);

        Task<Admission?> GetByIdAsync(int id);

        Task<List<Admission>> GetAllAsync(int pageIndex, int pageLength);
    }
}
