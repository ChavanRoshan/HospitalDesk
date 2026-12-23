using HospitalDesk.API.DTOs;
using HospitalDesk.API.Models;

namespace HospitalDesk.API.Services
{
    public interface IPatientService 
    {
        Task<List<Patient>> GetPatientsAsync();

        Task<Patient> AddPatientAsync(PatientCreateDto dto);
        Task<Patient?> UpdatePatientAsync(int id, PatientCreateDto dto);
    }
}
