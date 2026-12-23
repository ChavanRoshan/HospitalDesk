using HospitalDesk.API.Data;
using HospitalDesk.API.DTOs;
using HospitalDesk.API.Models;
using HospitalDesk.API.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;

namespace HospitalDesk.API.Services
{
    public class PatientService : IPatientService
    {
        private readonly IPatientRepository _patientRepository;

        public PatientService(IPatientRepository patientRepository)
        {
            _patientRepository = patientRepository;
        }

        public async Task<List<Patient>> GetPatientsAsync()
        {
            return await _patientRepository.GetAllAsync();
        }

        public async Task<Patient> AddPatientAsync(PatientCreateDto dto)
        {
            var patient = new Patient
            {
                PatientName = dto.PatientName,
                Age = dto.Age,
                Gender = dto.Gender,
                MobileNumber = dto.MobileNumber
            };

           await _patientRepository.AddAsync(patient);

           // await _patientRepository.SaveChangesAsync();

            return patient;
        }


        public async Task<Patient?> UpdatePatientAsync(int id, PatientCreateDto dto)
        {
            var patient = await _patientRepository.GetByIdAsync(id);

            if (patient == null)
            {
                return null;
            }

            patient.PatientName = dto.PatientName;
            patient.Age = dto.Age;
            patient.Gender = dto.Gender;
            patient.MobileNumber = dto.MobileNumber;

            await _patientRepository.UpdateAsync(patient);

            return patient;
        }
    }
}
