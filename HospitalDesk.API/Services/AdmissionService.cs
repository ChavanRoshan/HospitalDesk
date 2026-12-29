
using HospitalDesk.API.DTOs;
using HospitalDesk.API.Models;
using HospitalDesk.API.Repositories;

namespace HospitalDesk.API.Services
{
    public class AdmissionService : IAdmissionService
    {
        private readonly IAdmissionRepository _admissionRepository;
        private readonly IPatientRepository _patientRepository;

        public AdmissionService(
            IAdmissionRepository admissionRepository,
            IPatientRepository patientRepository)
        {
            _admissionRepository = admissionRepository;
            _patientRepository = patientRepository;
        }

        // Add Admission
        public async Task<Admission?> AddAdmissionAsync(AdmissionCreateDto dto)
        {
            // Check whether patient exists
            var patient = await _patientRepository
                .GetByIdAsync(dto.PatientId);

            if (patient == null)
            {
                return null;
            }

            var admission = new Admission
            {
                PatientId = dto.PatientId,
                AdmissionDate = dto.AdmissionDate,
                RoomNumber = dto.RoomNumber,
                Diagnosis = dto.Diagnosis
            };

            await _admissionRepository.AddAsync(admission);

            return admission;
        }

        // Get All Admissions
        public async Task<List<Admission>> GetAdmissionsAsync(int pageIndex, int pageLength)
        {
            return await _admissionRepository.GetAllAsync(pageIndex, pageLength);
        }

        // Get Admission By Id
        public async Task<Admission?> GetAdmissionByIdAsync(int id)
        {
            return await _admissionRepository.GetByIdAsync(id);
        }
    }
}
